using System.IO;
using System.Runtime.Versioning;
using LunaBridge.Core.Protocol;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.Advertisement;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Storage.Streams;

namespace LunaBridge.Core.Pairing;

/// <summary>
/// The real BLE link to the Luna Ultra: scans for the camera's advertisement,
/// opens the BE80 GATT service, subscribes to notifications on BE82 and writes
/// frames to BE81 in ATT-sized chunks.
/// </summary>
/// <remarks>
/// This class only moves bytes. Framing, the P-256/AES-GCM handshake and the
/// authorization dance live in <see cref="LunaBleSession"/> so they stay testable
/// without a radio.
/// </remarks>
[SupportedOSPlatform("windows10.0.19041.0")]
public sealed class LunaWinRtBleTransport : ILunaBleTransport
{
    private static readonly Guid ServiceGuid = Guid.Parse(LunaBle.ServiceUuid);
    private static readonly Guid WriteGuid = Guid.Parse(LunaBle.WriteUuid);
    private static readonly Guid NotifyGuid = Guid.Parse(LunaBle.NotifyUuid);

    /// <summary>ATT payload of the unnegotiated default MTU (23 − 3); fallback chunk size.</summary>
    private const int DefaultChunk = 20;

    private readonly string? _nameFilter;
    private readonly TimeSpan _scanTimeout;
    private readonly Action<string>? _trace;

    /// <summary>Devices seen this session; a wrong family member stays on the skip list.</summary>
    private readonly BleCandidateList _candidates = new();

    /// <summary>How many BE80 devices may be tried before giving up.</summary>
    private const int MaxCandidates = 3;

    /// <summary>Time a freshly connected device gets to send its first UCD2 frame.</summary>
    private static readonly TimeSpan HandshakeTimeout = TimeSpan.FromSeconds(6);

    private BluetoothLEDevice? _device;
    private GattDeviceService? _service;
    private GattCharacteristic? _writeCharacteristic;
    private GattCharacteristic? _notifyCharacteristic;

    public LunaWinRtBleTransport(string? nameFilter = null, TimeSpan? scanTimeout = null, Action<string>? trace = null)
    {
        _nameFilter = string.IsNullOrWhiteSpace(nameFilter) ? null : nameFilter.Trim();
        _scanTimeout = scanTimeout ?? TimeSpan.FromSeconds(15);
        _trace = trace;
    }

    public bool IsConnected { get; private set; }

    /// <summary>Name the camera advertised; only known after a successful scan.</summary>
    public string? DeviceName { get; private set; }

    /// <summary>Bluetooth address of the connected camera, for logs and reconnects.</summary>
    public ulong? BluetoothAddress { get; private set; }

    public event Action<byte[]>? NotificationReceived;

    public event Action<Exception>? Faulted;

    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        for (var attempt = 1; ; attempt++)
        {
            var address = await FindCameraAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                await ConnectAsync(address, cancellationToken).ConfigureAwait(false);
                return;
            }
            catch (LunaBleNotACameraException ex) when (attempt < MaxCandidates)
            {
                // BE80 is shared across the Luna family: the strongest device is not
                // necessarily the camera, so blacklist it and try the next one. The
                // name is blacklisted too — a rotating Bluetooth address would
                // otherwise bring the same device back under a new address.
                Trace($"{ex.Message} — nächstes Gerät");
                _candidates.Skip(address);
                _candidates.SkipName(DeviceName ?? string.Empty);
            }
        }
    }

    /// <summary>Connects to a known address, skipping the scan.</summary>
    public async Task ConnectAsync(ulong bluetoothAddress, CancellationToken cancellationToken = default)
    {
        BluetoothAddress = bluetoothAddress;
        _device = await BluetoothLEDevice.FromBluetoothAddressAsync(bluetoothAddress);
        if (_device is null)
        {
            throw new IOException($"Bluetooth-Gerät {bluetoothAddress:X} ist nicht mehr erreichbar.");
        }

        DeviceName = _device.Name;
        _device.ConnectionStatusChanged += OnConnectionStatusChanged;

        var services = await _device.GetGattServicesForUuidAsync(ServiceGuid, BluetoothCacheMode.Uncached);
        if (services.Status != GattCommunicationStatus.Success || services.Services.Count == 0)
        {
            throw new IOException($"GATT-Dienst BE80 nicht verfügbar ({services.Status}). Kamera eingeschaltet und in Reichweite?");
        }

        _service = services.Services[0];

        _writeCharacteristic = await RequireCharacteristicAsync(WriteGuid, "BE81 (Schreiben)");
        _notifyCharacteristic = await RequireCharacteristicAsync(NotifyGuid, "BE82 (Benachrichtigungen)");

        _notifyCharacteristic.ValueChanged += OnValueChanged;
        var cccd = await _notifyCharacteristic.WriteClientCharacteristicConfigurationDescriptorAsync(
            GattClientCharacteristicConfigurationDescriptorValue.Notify);
        if (cccd != GattCommunicationStatus.Success)
        {
            throw new IOException($"Benachrichtigungen auf BE82 konnten nicht aktiviert werden ({cccd}).");
        }

        IsConnected = true;
        Trace($"verbunden mit {DeviceName ?? "?"} ({bluetoothAddress:X})");

        // Only a device that actually speaks UCD2 is the camera; a family member
        // that merely advertises BE80 answers the GATT setup and then stays silent.
        var handshake = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void WatchForUcd2(byte[] bytes)
        {
            if (bytes.AsSpan().StartsWith(Ucd2Frame.Magic))
            {
                handshake.TrySetResult();
            }
        }

        NotificationReceived += WatchForUcd2;
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(HandshakeTimeout);
            await using var registration = timeout.Token.Register(() => handshake.TrySetCanceled(timeout.Token));
            await handshake.Task.ConfigureAwait(false);
            Trace("UCD2-Handshake empfangen");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            await TeardownAsync().ConfigureAwait(false);
            throw new LunaBleNotACameraException(
                $"{DeviceName ?? "?"} ({bluetoothAddress:X}) sendet kein UCD2");
        }
        finally
        {
            NotificationReceived -= WatchForUcd2;
        }
    }

    public async Task SendAsync(byte[] frame, string label, CancellationToken cancellationToken = default)
    {
        var characteristic = _writeCharacteristic
            ?? throw new InvalidOperationException("Nicht verbunden: zuerst ConnectAsync aufrufen.");

        try
        {
            await WriteChunkedAsync(characteristic, frame, LunaBle.WriteMaxLength, cancellationToken);
        }
        catch (IOException) when (frame.Length > DefaultChunk)
        {
            // Some hosts negotiate a smaller ATT MTU; retry the frame in default-sized chunks.
            Trace($"{label}: Schreiben in {LunaBle.WriteMaxLength}-B-Blöcken abgelehnt — erneuter Versuch mit {DefaultChunk} B");
            await WriteChunkedAsync(characteristic, frame, DefaultChunk, cancellationToken);
        }

        Trace($"TX {label} ({frame.Length} B): {ToHex(frame)}");
    }

    private async Task WriteChunkedAsync(GattCharacteristic characteristic, byte[] frame, int chunk, CancellationToken cancellationToken)
    {
        for (var offset = 0; offset < frame.Length; offset += chunk)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var count = Math.Min(chunk, frame.Length - offset);

            using var writer = new DataWriter();
            writer.WriteBytes(frame.AsSpan(offset, count).ToArray());
            var buffer = writer.DetachBuffer();

            var result = await characteristic.WriteValueWithResultAsync(buffer, GattWriteOption.WriteWithResponse);
            if (result.Status != GattCommunicationStatus.Success)
            {
                throw new IOException(
                    $"Schreiben auf BE81 fehlgeschlagen ({result.Status}, Protokollfehler {result.ProtocolError}, {count} B ab Offset {offset}).");
            }
        }
    }

    private async Task<GattCharacteristic> RequireCharacteristicAsync(Guid uuid, string role)
    {
        var result = await _service!.GetCharacteristicsForUuidAsync(uuid, BluetoothCacheMode.Uncached);
        if (result.Status != GattCommunicationStatus.Success || result.Characteristics.Count == 0)
        {
            throw new IOException($"Charakteristik {role} fehlt ({result.Status}).");
        }

        return result.Characteristics[0];
    }

    /// <summary>
    /// What the scans saw, so a caller can report why no camera was found.
    /// </summary>
    public string ScanSummary
    {
        get
        {
            lock (_candidates)
            {
                var names = _candidates.Names;
                var who = names.Count > 0 ? $" ({string.Join(", ", names)})" : string.Empty;
                return $"{_candidates.Count} BE80-Gerät(e) in Reichweite{who}, "
                     + $"{_candidates.SkippedCount} davon ohne UCD2-Protokoll";
            }
        }
    }

    private async Task<ulong> FindCameraAsync(CancellationToken cancellationToken)
    {
        var watcher = new BluetoothLEAdvertisementWatcher { ScanningMode = BluetoothLEScanningMode.Active };

        void OnAdvertisement(BluetoothLEAdvertisementWatcher sender, BluetoothLEAdvertisementReceivedEventArgs args)
        {
            var name = args.Advertisement.LocalName ?? string.Empty;
            var advertisesService = args.Advertisement.ServiceUuids.Contains(ServiceGuid);
            var looksLikeLuna = advertisesService
                || name.Contains("luna", StringComparison.OrdinalIgnoreCase)
                || name.Contains("insta360", StringComparison.OrdinalIgnoreCase);
            var nameMatches = string.IsNullOrEmpty(_nameFilter)
                || name.Contains(_nameFilter!, StringComparison.OrdinalIgnoreCase);

            if (!looksLikeLuna || !nameMatches) return;

            lock (_candidates)
            {
                if (_candidates.Add(args.BluetoothAddress, name, args.RawSignalStrengthInDBm))
                {
                    Trace($"gesehen: {name} [{args.BluetoothAddress:X}] RSSI {args.RawSignalStrengthInDBm} dBm"
                          + (advertisesService ? " (Dienst BE80)" : string.Empty));
                }
            }
        }

        watcher.Received += OnAdvertisement;
        watcher.Start();
        try
        {
            // Several Insta360 devices can be in range at once (BE80 is shared), so
            // listen a moment and take the strongest instead of whichever answers
            // first; the handshake then confirms which one is the camera.
            var settle = TimeSpan.FromSeconds(2.5);
            var deadline = Environment.TickCount64 + (long)_scanTimeout.TotalMilliseconds;

            while (Environment.TickCount64 < deadline)
            {
                await Task.Delay(settle, cancellationToken).ConfigureAwait(false);

                BleCandidateList.Candidate best;
                int seen;
                lock (_candidates)
                {
                    if (_candidates.Strongest() is not { } candidate)
                    {
                        continue;
                    }

                    best = candidate;
                    seen = _candidates.Count;
                }

                Trace($"Kamera gewählt: {best.Name} [{best.Address:X}] RSSI {best.Rssi} dBm"
                      + (seen > 1 ? $" (von {seen} Kandidaten)" : string.Empty));
                return best.Address;
            }

            var hint = string.IsNullOrEmpty(_nameFilter) ? string.Empty : $" mit dem Namen \u201e{_nameFilter}\u201c";
            throw new IOException(
                $"Keine Luna-Kamera{hint} gefunden ({_scanTimeout.TotalSeconds:0} s Scan: {ScanSummary}). " +
                "Kameradisplay einschalten (weckt das BLE), eine Insta360-App am Handy trennen, "
                + "Bluetooth am PC aktivieren, Abstand < 2 m.");
        }
        finally
        {
            watcher.Received -= OnAdvertisement;
            watcher.Stop();
        }
    }

    private void OnValueChanged(GattCharacteristic sender, GattValueChangedEventArgs args)
    {
        var buffer = args.CharacteristicValue;
        var bytes = new byte[buffer.Length];
        using (var reader = DataReader.FromBuffer(buffer))
        {
            reader.ReadBytes(bytes);
        }

        Trace($"RX {(sender.Uuid == NotifyGuid ? "BE82" : sender.Uuid.ToString())} ({bytes.Length} B): {ToHex(bytes)}");
        NotificationReceived?.Invoke(bytes);
    }

    private void OnConnectionStatusChanged(BluetoothLEDevice sender, object args)
    {
        if (sender.ConnectionStatus == BluetoothConnectionStatus.Disconnected && IsConnected)
        {
            IsConnected = false;
            Faulted?.Invoke(new IOException("Bluetooth-Verbindung zur Kamera wurde getrennt."));
        }
    }

    private void Trace(string message) => _trace?.Invoke(message);

    private static string ToHex(byte[] data) => data.Length <= 64
        ? Convert.ToHexString(data).ToLowerInvariant()
        : $"{Convert.ToHexString(data.AsSpan(0, 64)).ToLowerInvariant()}… ({data.Length} B)";

    public async ValueTask DisposeAsync() => await TeardownAsync().ConfigureAwait(false);

    /// <summary>Releases the GATT objects but keeps the transport (and its skip list) reusable.</summary>
    private async Task TeardownAsync()
    {
        IsConnected = false;

        if (_notifyCharacteristic is not null)
        {
            _notifyCharacteristic.ValueChanged -= OnValueChanged;
            try
            {
                await _notifyCharacteristic.WriteClientCharacteristicConfigurationDescriptorAsync(
                    GattClientCharacteristicConfigurationDescriptorValue.None);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                Trace($"Abmelden der Benachrichtigungen fehlgeschlagen: {ex.Message}");
            }
        }

        _notifyCharacteristic = null;
        _writeCharacteristic = null;
        _service?.Dispose();
        _service = null;

        if (_device is not null)
        {
            _device.ConnectionStatusChanged -= OnConnectionStatusChanged;
            _device.Dispose();
            _device = null;
        }
    }
}
