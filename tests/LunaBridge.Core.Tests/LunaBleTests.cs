using LunaBridge.Core.Pairing;
using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// The BLE port is checked against two independent references: byte-exact vectors
/// taken from diamondfsd/luna-ai-cut (MIT) and a scheme-3 crypto vector produced by
/// Node's crypto module (see the constants in <see cref="CryptoVector"/>), so the
/// P-256/HKDF/AES-GCM path is verified without the camera.
/// </summary>
public class LunaBleCodecTests
{
    [Fact]
    public void GetOptionsRequestMatchesTheReferenceBytes()
    {
        var body = LunaBleCodec.BuildGetOptionsRequest([36, 37, 43]);
        Assert.Equal("08240825082b", Convert.ToHexString(body).ToLowerInvariant());
    }

    [Fact]
    public void DirectMessageFrameMatchesTheReferenceHeader()
    {
        var content = LunaBleCodec.BuildGetOptionsRequest([36, 37, 43]);
        var frame = LunaBleCodec.BuildDirectMessageFrame(LunaBleCommand.GetOptions, content, messageId: 7, sequence: 1);

        Assert.Equal(31, frame.Length);
        Assert.Equal("55434432010c04010f000000", Convert.ToHexString(frame.AsSpan(0, 12)).ToLowerInvariant());
    }

    [Fact]
    public void DirectFrameRoundTrips()
    {
        var content = LunaBleCodec.BuildGetOptionsRequest([LunaBleOption.WifiInfo]);
        var frame = LunaBleCodec.BuildDirectMessageFrame(LunaBleCommand.CheckAuthorization, content, messageId: 7, sequence: 1);

        var message = LunaBleCodec.TryParseDirectFrame(frame);
        Assert.NotNull(message);
        Assert.Equal(LunaBleCommand.CheckAuthorization, message!.Code);
        Assert.Equal(7u, message.MessageId);
        Assert.Equal(content, message.Content);
        Assert.False(message.Encrypted);
    }

    [Fact]
    public void TamperedFrameIsRejected()
    {
        var frame = LunaBleCodec.BuildDirectMessageFrame(LunaBleCommand.GetOptions, [], messageId: 1, sequence: 1);
        frame[20] ^= 0xff;  // flip a body byte: the checksum must catch it
        Assert.Throws<LunaBleProtocolException>(() => LunaBleCodec.TryParseDirectFrame(frame));
    }

    [Fact]
    public void CheckAuthorizationRequestCarriesCallerAndInitiator()
    {
        var body = LunaBleCodec.BuildCheckAuthorizationRequest("LunaBridge");
        var fields = LunaProto.Parse(body);
        Assert.Equal("LunaBridge", LunaProto.StringField(fields, 1));
        Assert.Equal(LunaBleAuthorization.AndroidInitiator, LunaProto.NumberField(fields, 2));
    }

    [Fact]
    public void RequestAuthorizationAsksForTheWifiPassword()
    {
        var fields = LunaProto.Parse(LunaBleCodec.BuildRequestAuthorizationRequest());
        Assert.Equal(LunaBleAuthorization.WifiPassword, LunaProto.NumberField(fields, 1));
    }

    [Fact]
    public void EncryptCapabilityParsesRepeatedAndPackedSchemes()
    {
        var repeated = new List<byte>();
        LunaProto.WriteVarintField(repeated, 1, 3);
        LunaProto.WriteVarintField(repeated, 1, 2);
        Assert.Equal(new[] { 3, 2 }, LunaBleCodec.ParseEncryptCapabilityResponse(repeated.ToArray()).ToArray());

        var packed = new List<byte>();
        LunaProto.WriteBytesField(packed, 1, [3, 2]);
        Assert.Equal(new[] { 3, 2 }, LunaBleCodec.ParseEncryptCapabilityResponse(packed.ToArray()).ToArray());
    }

    [Fact]
    public void KeyExchangeCarriesSchemeThreeAndOurPublicKey()
    {
        using var session = new LunaCryptoSession();
        var fields = LunaProto.Parse(LunaBleCodec.BuildKeyExchangeRequest(session.PublicKey));

        Assert.Equal(3, LunaProto.NumberField(fields, 1));
        Assert.Equal(session.PublicKey, LunaProto.BytesField(fields, 2));
        Assert.Equal(65, session.PublicKey.Length);
        Assert.Equal(0x04, session.PublicKey[0]);
    }

    [Fact]
    public void KeyExchangeResponseParses()
    {
        using var camera = new LunaCryptoSession();
        var body = new List<byte>();
        LunaProto.WriteVarintField(body, 1, 0);
        LunaProto.WriteBytesField(body, 2, camera.PublicKey);

        var (errorCode, publicKey) = LunaBleCodec.ParseKeyExchangeResponse(body.ToArray());
        Assert.Equal(0, errorCode);
        Assert.Equal(camera.PublicKey, publicKey);
    }

    [Fact]
    public void AuthorizationResponsesParse()
    {
        var authorized = new List<byte>();
        LunaProto.WriteVarintField(authorized, 1, LunaBleAuthorization.Success);
        Assert.Equal(0, LunaBleCodec.ParseCheckAuthorizationStatus(authorized.ToArray()));

        var needsRequest = new List<byte>();
        LunaProto.WriteVarintField(needsRequest, 1, LunaBleAuthorization.Rejected);
        Assert.Equal(1, LunaBleCodec.ParseCheckAuthorizationStatus(needsRequest.ToArray()));

        var notification = new List<byte>();
        LunaProto.WriteVarintField(notification, 1, LunaBleAuthorization.Success);
        LunaProto.WriteVarintField(notification, 2, LunaBleAuthorization.WifiPassword);
        Assert.Equal((0, 1), LunaBleCodec.ParseAuthorizationNotification(notification.ToArray()));
    }

    [Fact]
    public void WifiInfoParsesOutOfTheGetOptionsResponse()
    {
        var wifi = new List<byte>();
        LunaProto.WriteStringField(wifi, 1, "Insta360 Luna Ultra.OSC");
        LunaProto.WriteStringField(wifi, 2, "luna-secret");

        var options = new List<byte>();
        LunaProto.WriteBytesField(options, LunaBleOption.WifiInfo, wifi.ToArray());

        var response = new List<byte>();
        LunaProto.WriteBytesField(response, 2, options.ToArray());

        var credentials = LunaBleCodec.ParseWifiInfo(response.ToArray());
        Assert.NotNull(credentials);
        Assert.Equal("Insta360 Luna Ultra.OSC", credentials!.Ssid);
        Assert.Equal("luna-secret", credentials.Password);
    }

    [Fact]
    public void EncryptedFrameLayoutMatchesTheReference()
    {
        using var session = TestSession();
        var plaintext = new byte[] { 1, 2, 3, 4, 5 };
        var aad = LunaBleCodec.EncryptedAad(0x21, plaintext.Length);
        var (nonce, ciphertext, tag) = session.Encrypt(plaintext, aad);

        var frame = LunaBleCodec.BuildEncryptedMessageFrame(ciphertext, nonce, tag, 0x21);
        Assert.Equal(0x2b, frame[5]);                 // header length: 12 + 2 + 29
        Assert.Equal(0x40, frame[12]);                // encryption option
        Assert.Equal(29, frame[13]);
        Assert.Equal(3, frame[14]);                   // scheme
        Assert.Equal(nonce, frame[15..27]);
        Assert.Equal(tag, frame[27..43]);
        Assert.Equal(ciphertext, frame[43..^4]);
        Assert.Equal(43 + ciphertext.Length + 4, frame.Length);

        var parsed = LunaBleCodec.TryParseEncryptedFrame(frame);
        Assert.NotNull(parsed);
        Assert.Equal(0x21, parsed!.Sequence);
        Assert.Equal(3, parsed.Scheme);
        Assert.Equal(aad, parsed.Aad);
        Assert.Equal(plaintext, session.Decrypt(parsed));
    }

    [Fact]
    public void CorruptEncryptedFrameIsRejected()
    {
        using var session = TestSession();
        var aad = LunaBleCodec.EncryptedAad(1, 4);
        var (nonce, ciphertext, tag) = session.Encrypt([9, 9, 9, 9], aad);
        var frame = LunaBleCodec.BuildEncryptedMessageFrame(ciphertext, nonce, tag, 1);
        frame[^1] ^= 0xff;  // break the checksum

        Assert.Throws<LunaBleProtocolException>(() => LunaBleCodec.TryParseEncryptedFrame(frame));
    }

    // ---- scheme-3 crypto, cross-checked against node's crypto module ----------------

    /// <summary>
    /// Produced by running the reference HKDF/AES-GCM steps in Node with these fixed
    /// keys (see scratch ref/gen-vector.cjs). Two independent implementations must
    /// agree byte for byte, otherwise the camera cannot decrypt us.
    /// </summary>
    private static class CryptoVector
    {
        public const string AlicePrivate = "1111111111111111111111111111111111111111111111111111111111111111";
        public const string AlicePublic = "040217e617f0b6443928278f96999e69a23a4f2c152bdf6d6cdf66e5b80282d4ed194a7debcb97712d2dda3ca85aa8765a56f45fc758599652f2897c65306e5794";
        public const string BobPublic = "04d65a93977caa3d1b081852ff57a79e465f1660577304baead505dd3a48589cf350185e895372df6221ea3a137557e473fddb6755f05bd507c3c533fce9c91285";
        public const string SharedSecret = "ccfc261f58193c98ca4ad4a53bbac6f0ee29bc4d48438090446908622ca79af6";
        public const string SessionKey = "20aa0a2efe9fe09abad42e9f79fdd595";
        public const string Nonce = "0a0a0a0a0a0a0a0a0a0a0a0a";
        public const string Aad = "6c756e612d626c652d6161642d766563746f72";
        public const string Plaintext = "6c756e612d626c652d706c61696e746578742d766563746f72";
        public const string Ciphertext = "433f29698ee9fce90eebd143f8275b4bd4e617fb970c4ebf7d";
        public const string Tag = "fbe74140c4a165b895f5ed9af1e70950";
    }

    [Fact]
    public void SessionKeyDerivationMatchesNode()
    {
        var derived = LunaCryptoSession.DeriveSessionKey(Convert.FromHexString(CryptoVector.SharedSecret));
        Assert.Equal(CryptoVector.SessionKey, Convert.ToHexString(derived).ToLowerInvariant());
    }

    [Fact]
    public void PublicKeyExportMatchesNode()
    {
        using var session = LunaCryptoSession.FromPrivateKey(Convert.FromHexString(CryptoVector.AlicePrivate));
        Assert.Equal(CryptoVector.AlicePublic, Convert.ToHexString(session.PublicKey).ToLowerInvariant());
    }

    [Fact]
    public void EncryptMatchesNodeBitForBit()
    {
        using var session = LunaCryptoSession.FromPrivateKey(Convert.FromHexString(CryptoVector.AlicePrivate));
        session.Complete(Convert.FromHexString(CryptoVector.BobPublic));

        var (nonce, ciphertext, tag) = session.Encrypt(
            Convert.FromHexString(CryptoVector.Plaintext),
            Convert.FromHexString(CryptoVector.Aad),
            Convert.FromHexString(CryptoVector.Nonce));

        Assert.Equal(CryptoVector.Nonce, Convert.ToHexString(nonce).ToLowerInvariant());
        Assert.Equal(CryptoVector.Ciphertext, Convert.ToHexString(ciphertext).ToLowerInvariant());
        Assert.Equal(CryptoVector.Tag, Convert.ToHexString(tag).ToLowerInvariant());
    }

    [Fact]
    public void BothSidesDeriveTheSameKeyAndCanTalk()
    {
        using var ours = new LunaCryptoSession();
        using var camera = new LunaCryptoSession();
        ours.Complete(camera.PublicKey);
        camera.Complete(ours.PublicKey);

        var plaintext = "wifi-credentials"u8.ToArray();
        var aad = LunaBleCodec.EncryptedAad(7, plaintext.Length);
        var (nonce, ciphertext, tag) = ours.Encrypt(plaintext, aad);

        var frame = LunaBleCodec.BuildEncryptedMessageFrame(ciphertext, nonce, tag, 7);
        var parsed = LunaBleCodec.TryParseEncryptedFrame(frame);
        Assert.NotNull(parsed);
        Assert.Equal(plaintext, camera.Decrypt(parsed!));
    }

    [Fact]
    public void DecryptOfTamperedCiphertextThrows()
    {
        using var ours = new LunaCryptoSession();
        using var camera = new LunaCryptoSession();
        ours.Complete(camera.PublicKey);
        camera.Complete(ours.PublicKey);

        var aad = LunaBleCodec.EncryptedAad(1, 5);
        var (nonce, ciphertext, tag) = ours.Encrypt([1, 2, 3, 4, 5], aad);
        ciphertext[0] ^= 0xff;

        Assert.Throws<System.Security.Cryptography.AuthenticationTagMismatchException>(
            () => camera.Decrypt(new LunaEncryptedFrame(1, 3, nonce, tag, ciphertext, aad)));
    }

    private static LunaCryptoSession TestSession()
    {
        var session = new LunaCryptoSession();
        using var peer = new LunaCryptoSession();
        session.Complete(peer.PublicKey);
        return session;
    }
}

/// <summary>
/// Drives the whole BLE conversation against a scripted camera, so the message ids,
/// response matching, heartbeat handling, notification chunking and the encrypted
/// Wi-Fi read are exercised without hardware.
/// </summary>
public class LunaBleSessionTests
{
    private const string ExpectedSsid = "Insta360 Luna Ultra.OSC";
    private const string ExpectedPassword = "luna-secret-42";

    [Fact]
    public async Task SessionReadsWifiCredentialsAfterCameraApproval()
    {
        await using var camera = new ScriptedCamera();
        await using var session = new LunaBleSession(camera, "LunaBridge");
        session.OnProgress = (state, _) => camera.ReportedStates.Add(state);

        var credentials = await session.ReadWifiCredentialsAsync();

        Assert.Equal(ExpectedSsid, credentials.Ssid);
        Assert.Equal(ExpectedPassword, credentials.Password);
        Assert.True(camera.SawEncryptedRequest, "die WLAN-Abfrage muss verschlüsselt gewesen sein");
        Assert.Equal(1, camera.SchemeQueries);
        Assert.Contains(PairingState.AwaitingCameraApproval, camera.ReportedStates);
        Assert.Contains(PairingState.ReadingWifiCredentials, camera.ReportedStates);
    }

    [Fact]
    public async Task SessionFailsWhenTheCameraOffersNoSchemeThree()
    {
        await using var camera = new ScriptedCamera { SupportedSchemes = [1, 2] };
        await using var session = new LunaBleSession(camera);

        var error = await Assert.ThrowsAsync<LunaBleProtocolException>(() => session.ReadWifiCredentialsAsync());
        Assert.Contains("Scheme 3", error.Message);
    }

    [Fact]
    public async Task SessionFailsWhenTheCameraRejectsTheRequest()
    {
        await using var camera = new ScriptedCamera { ApproveWifiAccess = false };
        await using var session = new LunaBleSession(camera);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => session.ReadWifiCredentialsAsync());
    }

    [Fact]
    public async Task InitializeWaitsForTheCameraHeartbeat()
    {
        await using var camera = new ScriptedCamera();
        await using var session = new LunaBleSession(camera);

        await session.InitializeAsync();
        Assert.True(camera.ConnectCount == 1);
    }

    [Fact]
    public async Task SessionReadsTheSerialAndModelFromTheDeviceInfoResponse()
    {
        await using var camera = new ScriptedCamera { DeviceSerial = "BTLA3ABD9SVKRS", DeviceModel = "Insta360 Luna Ultra" };
        await using var session = new LunaBleSession(camera);

        var credentials = await session.ReadWifiCredentialsAsync();

        Assert.Equal("BTLA3ABD9SVKRS", session.DeviceSerial);
        Assert.StartsWith("Insta360", session.DeviceModel);
        Assert.True(session.IsInsta360);
        Assert.Equal(ExpectedSsid, credentials.Ssid);
    }

    [Fact]
    public async Task SessionKeepsTheChunkWhenAHeartbeatSharesItWithTheApproval()
    {
        // A heartbeat packed into the same notification as the approval reply must
        // not cost the reply: the heartbeat frame is dropped, the rest is decoded.
        await using var camera = new ScriptedCamera { PackHeartbeatWithApproval = true };
        await using var session = new LunaBleSession(camera);
        session.OnProgress = (state, _) => camera.ReportedStates.Add(state);

        var credentials = await session.ReadWifiCredentialsAsync();

        Assert.Equal(ExpectedPassword, credentials.Password);
        Assert.Contains(PairingState.Paired, camera.ReportedStates);
    }

    /// <summary>
    /// The heartbeat the real Luna Ultra sends after connect and then about every
    /// three seconds; captured verbatim from the camera's notifications.
    /// </summary>
    internal static readonly byte[] Heartbeat =
    [
        0x55, 0x43, 0x44, 0x32, 0x01, 0x0c, 0x05, 0x09, 0x09, 0x00, 0x00, 0x00,
        0x79, 0x50, 0x02, 0x8d, 0xdc, 0xfb, 0xca, 0x00, 0x00,
        0x60, 0xcd, 0x90, 0x36,
    ];

    /// <summary>A fake BE80/81/82 peer: answers the ported protocol with real frames.</summary>
    private sealed class ScriptedCamera : ILunaBleTransport
    {
        private LunaCryptoSession? _crypto;
        private byte _sequence = 0x30;

        public int ConnectCount { get; private set; }
        public int SchemeQueries { get; private set; }
        public bool SawEncryptedRequest { get; private set; }
        public bool ApproveWifiAccess { get; init; } = true;
        public int[] SupportedSchemes { get; init; } = [3];
        public List<PairingState> ReportedStates { get; } = [];

        /// <summary>Serial the camera reports as option 15 (null = the camera says nothing).</summary>
        public string? DeviceSerial { get; init; }

        /// <summary>Model string the camera reports as option 48.</summary>
        public string? DeviceModel { get; init; }

        /// <summary>Pack the heartbeat and the approval into one notification, as a wide MTU can.</summary>
        public bool PackHeartbeatWithApproval { get; init; }

        public bool IsConnected { get; private set; }

        public event Action<byte[]>? NotificationReceived;
        public event Action<Exception>? Faulted;

        public Task ConnectAsync(CancellationToken cancellationToken = default)
        {
            ConnectCount++;
            IsConnected = true;
            // The camera greets with its type-5 heartbeat frame.
            Emit(Heartbeat);
            return Task.CompletedTask;
        }

        public Task SendAsync(byte[] frame, string label, CancellationToken cancellationToken = default)
        {
            var direct = LunaBleCodec.TryParseDirectFrame(frame);
            if (direct is not null)
            {
                Handle(direct, encrypted: false);
                return Task.CompletedTask;
            }

            var encrypted = LunaBleCodec.TryParseEncryptedFrame(frame);
            if (encrypted is not null && _crypto is { } crypto)
            {
                SawEncryptedRequest = true;
                Handle(LunaBleCodec.ParseMessageContent(crypto.Decrypt(encrypted), encrypted: true), encrypted: true);
                return Task.CompletedTask;
            }

            return Task.CompletedTask;
        }

        private void Handle(LunaBleMessage message, bool encrypted)
        {
            switch (message.Code)
            {
                case LunaBleCommand.GetOptions when !encrypted:
                {
                    var options = new List<byte>();
                    if (DeviceSerial is not null) LunaProto.WriteStringField(options, 15, DeviceSerial);
                    if (DeviceModel is not null) LunaProto.WriteStringField(options, 48, DeviceModel);

                    var response = new List<byte>();
                    if (options.Count > 0)
                    {
                        // Field 1 echoes the requested option types, field 2 carries the
                        // Options message — the shape the real camera answers option 48/15/11 with.
                        LunaProto.WriteVarintField(response, 1, 48);
                        LunaProto.WriteVarintField(response, 1, 15);
                        LunaProto.WriteVarintField(response, 1, 11);
                        LunaProto.WriteBytesField(response, 2, options.ToArray());
                    }

                    Respond(message, response.ToArray());
                    break;
                }

                case LunaBleCommand.EncryptCapabilityQuery:
                    SchemeQueries++;
                    var capability = new List<byte>();
                    foreach (var scheme in SupportedSchemes) LunaProto.WriteVarintField(capability, 1, scheme);
                    Respond(message, capability.ToArray());
                    break;

                case LunaBleCommand.EncryptKeyExchange:
                {
                    var (_, ourKey) = LunaBleCodec.ParseKeyExchangeResponse(message.Content);
                    _crypto = new LunaCryptoSession();
                    _crypto.Complete(ourKey!);
                    var body = new List<byte>();
                    LunaProto.WriteVarintField(body, 1, 0);
                    LunaProto.WriteBytesField(body, 2, _crypto.PublicKey);
                    Respond(message, body.ToArray());
                    break;
                }

                case LunaBleCommand.CheckAuthorization:
                {
                    // "1" = the camera wants an explicit request (cmd 86) before it asks the user.
                    var body = new List<byte>();
                    LunaProto.WriteVarintField(body, 1, LunaBleAuthorization.Rejected);
                    Respond(message, body.ToArray());
                    break;
                }

                case LunaBleCommand.RequestAuthorization:
                {
                    Respond(message, []);
                    // The user taps "allow" on the camera display.
                    var notification = new List<byte>();
                    LunaProto.WriteVarintField(notification, 1, ApproveWifiAccess ? LunaBleAuthorization.Success : LunaBleAuthorization.Rejected);
                    LunaProto.WriteVarintField(notification, 2, LunaBleAuthorization.WifiPassword);
                    var approval = LunaBleCodec.BuildDirectMessageFrame(LunaBleCommand.AuthorizationResult, notification.ToArray(), 0, _sequence);

                    if (PackHeartbeatWithApproval)
                    {
                        // One notification carrying a heartbeat *and* the approval: the
                        // parser must drop the heartbeat frame, not the whole chunk.
                        NotificationReceived?.Invoke([.. Heartbeat, .. approval]);
                    }
                    else
                    {
                        Emit(approval);
                    }
                    break;
                }

                case LunaBleCommand.GetOptions when encrypted:
                {
                    var wifi = new List<byte>();
                    LunaProto.WriteStringField(wifi, 1, ExpectedSsid);
                    LunaProto.WriteStringField(wifi, 2, ExpectedPassword);
                    var options = new List<byte>();
                    LunaProto.WriteBytesField(options, LunaBleOption.WifiInfo, wifi.ToArray());
                    var response = new List<byte>();
                    LunaProto.WriteBytesField(response, 2, options.ToArray());
                    Respond(message, response.ToArray(), encrypted: true);
                    break;
                }
            }
        }

        private void Respond(LunaBleMessage request, byte[] protobuf, bool encrypted = false)
        {
            var sequence = _sequence++;
            if (encrypted)
            {
                var plaintext = LunaCommands.BuildMessageBody(LunaCommands.ResponseOk, request.MessageId, protobuf, request: false);
                var aad = LunaBleCodec.EncryptedAad(sequence, plaintext.Length);
                var (nonce, ciphertext, tag) = _crypto!.Encrypt(plaintext, aad);
                Emit(LunaBleCodec.BuildEncryptedMessageFrame(ciphertext, nonce, tag, sequence));
                return;
            }

            Emit(LunaBleCodec.BuildDirectMessageFrame(LunaCommands.ResponseOk, protobuf, request.MessageId, sequence));
        }

        /// <summary>Delivers a frame in two chunks, like the real ATT notifications.</summary>
        private void Emit(byte[] frame)
        {
            if (frame.Length < 6)
            {
                NotificationReceived?.Invoke(frame);
                return;
            }
            NotificationReceived?.Invoke(frame[..5]);
            NotificationReceived?.Invoke(frame[5..]);
        }

        public ValueTask DisposeAsync()
        {
            IsConnected = false;
            _crypto?.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
