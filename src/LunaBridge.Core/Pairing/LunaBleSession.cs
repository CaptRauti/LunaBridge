using System.Security.Cryptography;
using LunaBridge.Core.Protocol;

namespace LunaBridge.Core.Pairing;

/// <summary>Bytes-on-the-wire side of the BLE link; the session owns everything above it.</summary>
public interface ILunaBleTransport : IAsyncDisposable
{
    bool IsConnected { get; }

    Task ConnectAsync(CancellationToken cancellationToken = default);

    /// <summary>Writes one frame; implementations must chunk to <see cref="LunaBle.WriteMaxLength"/>.</summary>
    Task SendAsync(byte[] frame, string label, CancellationToken cancellationToken = default);

    /// <summary>Fires for every notification payload (chunk) received on BE82.</summary>
    event Action<byte[]>? NotificationReceived;

    event Action<Exception>? Faulted;
}

/// <summary>
/// The Luna BLE conversation: message ids, response matching, the authorization
/// dance and the scheme-3 encrypted read of the Wi-Fi credentials.
/// </summary>
/// <remarks>
/// Ported from diamondfsd/luna-ai-cut (MIT), <c>lunaBleSession.ts</c>. The
/// transport only moves bytes; no protocol knowledge leaks below this class.
/// </remarks>
public sealed class LunaBleSession : IAsyncDisposable
{
    public const int FirstNotifyTimeoutMs = 5_000;
    public const int ResponseTimeoutMs = 12_000;
    public const int DefaultAuthorizationTimeoutMs = 20_000;

    /// <summary>
    /// How long to wait for the camera's approval notification after cmd 86.
    /// A human has to tap the camera display, so the UI raises this well above the default.
    /// </summary>
    public int AuthorizationTimeoutMs { get; set; } = DefaultAuthorizationTimeoutMs;

    /// <summary>Model string reported by the camera, e.g. "Insta360 Luna Ultra".</summary>
    public string? DeviceModel { get; private set; }

    /// <summary>Camera serial reported by the camera, e.g. "BTLA3ABD9SVKRS".</summary>
    public string? DeviceSerial { get; private set; }

    /// <summary>Options the camera wants touched before it will talk about Wi-Fi (captured from the app).</summary>
    private static readonly int[] InitialOptionsA = [30, 19, 37, 22, 67, 97, 89, 116, 115, 114, 110, 85, 156, 135, 103, 150];
    private static readonly int[] InitialOptionsB = [149, 11, 147, 167, 157, 158, 180, 20, 165];

    private readonly ILunaBleTransport _transport;
    private readonly string _authorizationId;
    private readonly object _gate = new();
    private readonly List<LunaBleMessage> _messages = [];
    private readonly List<Waiter> _waiters = [];
    private readonly Dictionary<uint, ushort> _pendingCodes = [];
    private readonly TaskCompletionSource<bool> _firstNotify = new(TaskCreationOptions.RunContinuationsAsynchronously);

    private byte[] _receiveBuffer = [];
    private byte _sequence;
    private uint _messageId;
    private bool _initialized;
    private bool _closed;
    private bool _firstNotifySeen;
    private LunaCryptoSession? _cryptoSession;

    public LunaBleSession(ILunaBleTransport transport, string? authorizationId = null)
    {
        _transport = transport;
        _authorizationId = authorizationId ?? "LunaBridge";
        _transport.NotificationReceived += HandleNotification;
        _transport.Faulted += HandleTransportFault;
    }

    /// <summary>Progress hook for the UI; called from the session's own tasks.</summary>
    public Action<PairingState, string>? OnProgress { get; set; }

    /// <summary>Waits for the camera's first notification (its UCD2 handshake heartbeat).</summary>
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_initialized) return;
        if (_closed) throw new LunaBleProtocolException("the BLE session is already closed");

        Report(PairingState.Connecting, "Verbinde über Bluetooth LE …");
        await _transport.ConnectAsync(cancellationToken).ConfigureAwait(false);
        var completed = await Task.WhenAny(
            _firstNotify.Task,
            Task.Delay(FirstNotifyTimeoutMs, cancellationToken)).ConfigureAwait(false);
        if (completed != _firstNotify.Task)
        {
            cancellationToken.ThrowIfCancellationRequested();
            throw new TimeoutException("die Kamera hat sich nicht über Bluetooth gemeldet (UCD2-Handshake)");
        }

        await _firstNotify.Task.ConfigureAwait(false);
        _initialized = true;
        Report(PairingState.Authenticating, "BLE-Protokoll initialisiert, tausche Schlüssel (P-256) …");
    }

    /// <summary>The full ported flow: capability query, key exchange, authorization, encrypted Wi-Fi read.</summary>
    public async Task<LunaWifiCredentials> ReadWifiCredentialsAsync(CancellationToken cancellationToken = default)
    {
        await InitializeAsync(cancellationToken).ConfigureAwait(false);

        var deviceInfo = await SendCommandAsync(LunaBleCommand.GetOptions, LunaBleCodec.BuildGetOptionsRequest([48, 15, 11]),
            "GetOptions(Geräteinfo)", cancellationToken).ConfigureAwait(false);
        ReadDeviceInfo(deviceInfo.Content);
        if (DeviceSerial is not null || DeviceModel is not null)
        {
            Report(PairingState.Authenticating, $"Kamera: {DeviceModel ?? "Insta360"} · S/N {DeviceSerial ?? "unbekannt"}");
        }

        // BE80 is shared with other Insta360 families and older devices; only a
        // device that names itself Insta360 gets the encrypted session started.
        if (DeviceModel is not null && !IsInsta360)
        {
            throw new LunaBleProtocolException(
                $"das BLE-Gerät meldet sich als „{DeviceModel}“ — das ist keine Insta360-Kamera");
        }

        var capability = await SendCommandAsync(LunaBleCommand.EncryptCapabilityQuery, [],
            "Verschlüsselungsfähigkeit abfragen", cancellationToken).ConfigureAwait(false);
        var schemes = LunaBleCodec.ParseEncryptCapabilityResponse(capability.Content);
        if (!schemes.Contains(3))
            throw new LunaBleProtocolException($"die Kamera bietet kein Scheme 3 an (gemeldet: {string.Join(", ", schemes)})");

        _cryptoSession?.Dispose();
        _cryptoSession = new LunaCryptoSession();
        var keyResponse = await SendCommandAsync(LunaBleCommand.EncryptKeyExchange,
            LunaBleCodec.BuildKeyExchangeRequest(_cryptoSession.PublicKey),
            "Schlüsselaustausch (P-256)", cancellationToken).ConfigureAwait(false);
        var (errorCode, cameraKey) = LunaBleCodec.ParseKeyExchangeResponse(keyResponse.Content);
        if (cameraKey is null || cameraKey.Length != 65)
            throw new LunaBleProtocolException($"kein gültiger Kamerapublickey im Schlüsselaustausch (Fehlercode {errorCode})");
        _cryptoSession.Complete(cameraKey);

        await SendCommandAsync(LunaBleCommand.GetOptions, LunaBleCodec.BuildGetOptionsRequest(InitialOptionsA),
            "GetOptions(Initialisierung A)", cancellationToken).ConfigureAwait(false);
        await SendCommandAsync(LunaBleCommand.GetOptions, LunaBleCodec.BuildGetOptionsRequest(InitialOptionsB),
            "GetOptions(Initialisierung B)", cancellationToken).ConfigureAwait(false);

        var authorized = await CheckAuthorizationAsync(cancellationToken).ConfigureAwait(false);
        if (authorized is not true)
            throw new UnauthorizedAccessException(authorized is false
                ? "die Kamera hat den Zugriff auf die WLAN-Daten abgelehnt"
                : "Zeitüberschreitung beim Warten auf die Freigabe an der Kamera");

        Report(PairingState.ReadingWifiCredentials, "Lese WLAN-Zugangsdaten (verschlüsselt) …");
        var response = await SendEncryptedCommandAsync(LunaBleCommand.GetOptions,
            LunaBleCodec.BuildGetOptionsRequest([LunaBleOption.WifiInfo, LunaBleOption.WifiChannelList, LunaBleOption.WifiStatus]),
            "GetOptions(WLAN-Info)", cancellationToken).ConfigureAwait(false);
        var wifi = LunaBleCodec.ParseWifiInfo(response.Content);
        if (wifi is null) throw new LunaBleProtocolException("die Kamera hat keine WLAN-Zugangsdaten geliefert");

        Report(PairingState.Paired, $"WLAN-Zugangsdaten gelesen (SSID {wifi.Ssid}).");
        return wifi;
    }

    /// <summary>True when the camera identified itself as an Insta360 device.</summary>
    public bool IsInsta360 =>
        (DeviceModel?.Contains("insta360", StringComparison.OrdinalIgnoreCase) ?? false)
        || (DeviceSerial?.StartsWith("BTL", StringComparison.OrdinalIgnoreCase) ?? false);

    /// <summary>
    /// cmd 8 carries the requested option types (field 1) and the Options message
    /// (field 2); inside it field 15 is the serial and field 48 the model string.
    /// </summary>
    private void ReadDeviceInfo(ReadOnlySpan<byte> content)
    {
        var fields = LunaProto.Parse(content);
        if (LunaProto.BytesField(fields, 2) is not { } options) return;

        var parsed = LunaProto.Parse(options);
        DeviceSerial = (LunaProto.StringField(parsed, 15) ?? DeviceSerial)?.TrimEnd('\0', ' ');
        DeviceModel = (LunaProto.StringField(parsed, 48) ?? DeviceModel)?.TrimEnd('\0', ' ');
    }

    /// <summary>cmd 39, then cmd 86 + camera approval when the camera asks for it.</summary>
    public async Task<bool?> CheckAuthorizationAsync(CancellationToken cancellationToken = default)
    {
        var response = await SendCommandAsync(LunaBleCommand.CheckAuthorization,
            LunaBleCodec.BuildCheckAuthorizationRequest(_authorizationId),
            "Berechtigung prüfen", cancellationToken).ConfigureAwait(false);
        var status = LunaBleCodec.ParseCheckAuthorizationStatus(response.Content);
        if (status == LunaBleAuthorization.Success) return true;
        if (status != LunaBleAuthorization.Rejected) return null;

        await SendCommandAsync(LunaBleCommand.RequestAuthorization, LunaBleCodec.BuildRequestAuthorizationRequest(),
            "WLAN-Freigabe anfordern", cancellationToken).ConfigureAwait(false);
        Report(PairingState.AwaitingCameraApproval, "Bitte die Freigabe am Kameradisplay bestätigen …");

        var notification = await WaitForMessageAsync(
            message => message.Code is LunaBleCommand.AuthorizationResult or LunaBleCommand.AuthorizationCheckResult,
            AuthorizationTimeoutMs,
            cancellationToken).ConfigureAwait(false);
        if (notification is null) return null;

        var (result, operation) = LunaBleCodec.ParseAuthorizationNotification(notification.Content);
        if (operation is not (LunaBleAuthorization.WifiPassword or 0)) return null;
        return result switch
        {
            LunaBleAuthorization.Success => true,
            LunaBleAuthorization.Rejected or LunaBleAuthorization.Busy => false,
            _ => null,
        };
    }

    private async Task<LunaBleMessage> SendCommandAsync(ushort code, byte[] content, string label, CancellationToken cancellationToken)
    {
        var id = NextMessageId();
        _pendingCodes[id] = code;
        var pending = WaitForMessageAsync(message => message.MessageId == id, ResponseTimeoutMs, cancellationToken);
        try
        {
            var frame = LunaBleCodec.BuildDirectMessageFrame(code, content, id, NextSequence());
            await _transport.SendAsync(frame, label, cancellationToken).ConfigureAwait(false);
            return await pending.ConfigureAwait(false)
                ?? throw new TimeoutException($"keine BLE-Antwort auf {label} (cmd {code}, Nachricht {id}) innerhalb {ResponseTimeoutMs} ms");
        }
        catch
        {
            _pendingCodes.Remove(id);
            throw;
        }
    }

    private async Task<LunaBleMessage> SendEncryptedCommandAsync(ushort code, byte[] content, string label, CancellationToken cancellationToken)
    {
        var session = _cryptoSession ?? throw new LunaBleProtocolException("die verschlüsselte BLE-Session steht noch nicht");
        var id = NextMessageId();
        _pendingCodes[id] = code;
        var sequence = NextSequence();
        var plaintext = LunaCommands.BuildMessageBody(code, id, content);
        var aad = LunaBleCodec.EncryptedAad(sequence, plaintext.Length);
        var (nonce, ciphertext, tag) = session.Encrypt(plaintext, aad);
        var pending = WaitForMessageAsync(message => message.MessageId == id, ResponseTimeoutMs, cancellationToken);
        try
        {
            await _transport.SendAsync(LunaBleCodec.BuildEncryptedMessageFrame(ciphertext, nonce, tag, sequence), label, cancellationToken)
                .ConfigureAwait(false);
            return await pending.ConfigureAwait(false)
                ?? throw new TimeoutException($"keine verschlüsselte BLE-Antwort auf {label} (Nachricht {id})");
        }
        catch
        {
            _pendingCodes.Remove(id);
            throw;
        }
    }

    private async Task<LunaBleMessage?> WaitForMessageAsync(Func<LunaBleMessage, bool> predicate, int timeoutMs, CancellationToken cancellationToken)
    {
        Waiter waiter;
        lock (_gate)
        {
            var queued = _messages.FindIndex(message => predicate(message));
            if (queued >= 0)
            {
                var message = _messages[queued];
                _messages.RemoveAt(queued);
                return message;
            }
            if (_closed) throw new LunaBleProtocolException("the BLE session is already closed");
            waiter = new Waiter(predicate);
            _waiters.Add(waiter);
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(timeoutMs);
        try
        {
            return await waiter.Completion.Task.WaitAsync(timeout.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return null;
        }
        finally
        {
            lock (_gate) _waiters.Remove(waiter);
        }
    }

    private void HandleNotification(byte[] chunk)
    {
        if (!_firstNotifySeen)
        {
            _firstNotifySeen = true;
            _firstNotify.TrySetResult(true);
        }

        lock (_gate)
        {
            _receiveBuffer = [.. _receiveBuffer, .. chunk];
            ConsumeFrames();
        }
    }

    /// <summary>
    /// Frames are length-prefixed; a type-5 stream frame (the camera's periodic
    /// heartbeat) has a length field like every other frame and is consumed
    /// frame-exactly so it cannot swallow a reply that shares the chunk.
    /// </summary>
    private void ConsumeFrames()
    {
        while (_receiveBuffer.Length >= 3)
        {
            if (_receiveBuffer.Length >= 4 && _receiveBuffer.AsSpan(0, 4).SequenceEqual(Ucd2Frame.Magic))
            {
                if (_receiveBuffer.Length < 12) return;

                var type = _receiveBuffer[6];
                if (type is not ((byte)Ucd2FrameType.Message) and not ((byte)Ucd2FrameType.Stream))
                {
                    _receiveBuffer = _receiveBuffer[1..];
                    continue;
                }

                var headerLength = _receiveBuffer[5];
                var payloadLength = (int)System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(_receiveBuffer.AsSpan(8, 4));
                var totalLength = (headerLength == 0x0c ? 12 : headerLength) + payloadLength + 4;
                if (totalLength < 25 || totalLength > 1024 * 1024)
                {
                    _receiveBuffer = _receiveBuffer[1..];
                    continue;
                }
                if (_receiveBuffer.Length < totalLength) return;

                var frame = _receiveBuffer.AsSpan(0, totalLength).ToArray();
                _receiveBuffer = _receiveBuffer[totalLength..];

                if (type == (byte)Ucd2FrameType.Stream)
                {
                    // Camera heartbeat (type 5) — length-prefixed like a message, nothing to answer.
                    // It must be consumed frame-exact: the camera interleaves it with real
                    // notifications, and dropping the whole buffer could swallow the reply.
                    continue;
                }

                try
                {
                    if (headerLength == 0x0c)
                    {
                        if (LunaBleCodec.TryParseDirectFrame(frame) is { } message) PublishMessage(message);
                    }
                    else if (LunaBleCodec.TryParseEncryptedFrame(frame) is { } encrypted && _cryptoSession is { } session)
                    {
                        PublishMessage(LunaBleCodec.ParseMessageContent(session.Decrypt(encrypted), encrypted: true));
                    }
                }
                catch (Exception ex) when (ex is LunaBleProtocolException or CryptographicException)
                {
                    // A corrupt frame never kills the session; the next one is usually fine.
                }
                continue;
            }

            var index = IndexOfMagic(_receiveBuffer);
            if (index < 0)
            {
                var keep = Math.Min(3, _receiveBuffer.Length);
                _receiveBuffer = _receiveBuffer[^keep..];
                return;
            }
            _receiveBuffer = _receiveBuffer[index..];
        }
    }

    private static int IndexOfMagic(byte[] buffer)
    {
        var span = buffer.AsSpan();
        for (var i = 0; i + Ucd2Frame.Magic.Length <= span.Length; i++)
            if (span.Slice(i, Ucd2Frame.Magic.Length).SequenceEqual(Ucd2Frame.Magic)) return i;
        return -1;
    }

    private void PublishMessage(LunaBleMessage message)
    {
        if (message.WireCode == LunaCommands.ResponseOk)
        {
            var code = _pendingCodes.TryGetValue(message.MessageId, out var pending) ? pending : message.WireCode;
            _pendingCodes.Remove(message.MessageId);
            message = message with { Code = code };
        }

        Waiter? waiter = null;
        lock (_gate)
        {
            waiter = _waiters.FirstOrDefault(candidate => candidate.Predicate(message));
            if (waiter is not null) _waiters.Remove(waiter);
            else _messages.Add(message);
        }
        waiter?.Completion.TrySetResult(message);
    }

    private void HandleTransportFault(Exception error)
    {
        _closed = true;
        RejectPending();
        _firstNotify.TrySetException(error);
    }

    private void RejectPending()
    {
        List<Waiter> waiters;
        lock (_gate)
        {
            waiters = [.. _waiters];
            _waiters.Clear();
        }
        foreach (var waiter in waiters) waiter.Completion.TrySetResult(null);
    }

    private uint NextMessageId() => _messageId = _messageId >= 0x3ffffffe ? 1 : _messageId + 1;

    private byte NextSequence() => _sequence = (byte)((_sequence + 1) & 0xff);

    private void Report(PairingState state, string message) => OnProgress?.Invoke(state, message);

    public async ValueTask DisposeAsync()
    {
        _closed = true;
        RejectPending();
        _cryptoSession?.Dispose();
        _transport.NotificationReceived -= HandleNotification;
        _transport.Faulted -= HandleTransportFault;
        await _transport.DisposeAsync().ConfigureAwait(false);
    }

    private sealed class Waiter(Func<LunaBleMessage, bool> predicate)
    {
        public Func<LunaBleMessage, bool> Predicate { get; } = predicate;
        public TaskCompletionSource<LunaBleMessage?> Completion { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
