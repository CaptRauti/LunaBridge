using System.Security.Cryptography;

namespace LunaBridge.Core.Pairing;

/// <summary>
/// The scheme-3 key agreement used by the Luna BLE channel: ephemeral P-256 ECDH,
/// then an HKDF-style derivation down to a 128-bit AES-GCM session key.
/// </summary>
/// <remarks>
/// Ported from diamondfsd/luna-ai-cut (MIT). Note the argument order in the first
/// HMAC: the literal "UCD2-ENCRYPT" is the <em>key</em> and the ECDH secret is the
/// message. Unusual, but that is what the camera does.
/// </remarks>
public sealed class LunaCryptoSession : IDisposable
{
    private static ReadOnlySpan<byte> PrkKey => "UCD2-ENCRYPT"u8;
    private static ReadOnlySpan<byte> SessionInfo => "AES-SESSION-KEY"u8;

    private readonly ECDiffieHellman _ecdh;
    private byte[]? _sessionKey;

    public LunaCryptoSession() : this(ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256)) { }

    private LunaCryptoSession(ECDiffieHellman ecdh)
    {
        _ecdh = ecdh;
        PublicKey = ExportUncompressed(ecdh);
    }

    /// <summary>Our 65-byte uncompressed public key, sent in cmd 241.</summary>
    public byte[] PublicKey { get; }

    public bool IsEstablished => _sessionKey is not null;

    /// <summary>
    /// Rebuilds a session from a known private scalar so key agreement can be checked
    /// against fixed vectors. Not used by the pairing flow.
    /// </summary>
    public static LunaCryptoSession FromPrivateKey(ReadOnlySpan<byte> privateScalar)
    {
        var ecdh = ECDiffieHellman.Create(new ECParameters
        {
            Curve = ECCurve.NamedCurves.nistP256,
            D = privateScalar.ToArray(),
        });
        return new LunaCryptoSession(ecdh);
    }

    /// <summary>Completes the handshake with the camera's public key from cmd 241.</summary>
    public void Complete(ReadOnlySpan<byte> peerPublicKey)
    {
        if (peerPublicKey.Length != 65 || peerPublicKey[0] != 0x04)
            throw new LunaBleProtocolException("camera public key must be 65 bytes, uncompressed");

        using var peer = ECDiffieHellman.Create(new ECParameters
        {
            Curve = ECCurve.NamedCurves.nistP256,
            Q = new ECPoint
            {
                X = peerPublicKey.Slice(1, 32).ToArray(),
                Y = peerPublicKey.Slice(33, 32).ToArray(),
            },
        });
        _sessionKey = DeriveSessionKey(_ecdh.DeriveRawSecretAgreement(peer.PublicKey));
    }

    /// <summary>HKDF-style derivation from the raw ECDH secret (the X coordinate).</summary>
    public static byte[] DeriveSessionKey(ReadOnlySpan<byte> sharedSecret)
    {
        using var prk = new HMACSHA256(PrkKey.ToArray());
        var prkValue = prk.ComputeHash(sharedSecret.ToArray());

        var info = new byte[SessionInfo.Length + 1];
        SessionInfo.CopyTo(info);
        info[^1] = 0x01;

        using var expand = new HMACSHA256(prkValue);
        var okm = expand.ComputeHash(info);
        return okm[..16];
    }

    public (byte[] Nonce, byte[] Ciphertext, byte[] AuthTag) Encrypt(ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> aad) =>
        Encrypt(plaintext, aad, RandomNumberGenerator.GetBytes(12));

    /// <summary>Encrypts with a caller-supplied nonce (fixed nonces exist only for tests).</summary>
    public (byte[] Nonce, byte[] Ciphertext, byte[] AuthTag) Encrypt(ReadOnlySpan<byte> plaintext, ReadOnlySpan<byte> aad, byte[] nonce)
    {
        var key = _sessionKey ?? throw new LunaBleProtocolException("the BLE crypto session is not established yet");
        if (nonce.Length != 12) throw new LunaBleProtocolException("the AES-GCM nonce must be 12 bytes");

        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[16];
        using var aes = new AesGcm(key, tag.Length);
        aes.Encrypt(nonce, plaintext, ciphertext, tag, aad);
        return (nonce, ciphertext, tag);
    }

    public byte[] Decrypt(LunaEncryptedFrame frame)
    {
        var key = _sessionKey ?? throw new LunaBleProtocolException("the BLE crypto session is not established yet");
        var plaintext = new byte[frame.Ciphertext.Length];
        using var aes = new AesGcm(key, frame.AuthTag.Length);
        aes.Decrypt(frame.Nonce, frame.Ciphertext, frame.AuthTag, plaintext, frame.Aad);
        return plaintext;
    }

    private static byte[] ExportUncompressed(ECDiffieHellman ecdh)
    {
        var parameters = ecdh.ExportParameters(false);
        var key = new byte[65];
        key[0] = 0x04;
        // X/Y come back without leading zeros, so right-align them into 32-byte slots.
        parameters.Q.X!.CopyTo(key, 1 + 32 - parameters.Q.X!.Length);
        parameters.Q.Y!.CopyTo(key, 33 + 32 - parameters.Q.Y!.Length);
        return key;
    }

    public void Dispose() => _ecdh.Dispose();
}
