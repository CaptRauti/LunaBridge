using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading.Channels;
using LunaBridge.Client.Localization;
using LunaBridge.Core.Pairing;

namespace LunaBridge.Client;

/// <summary>
/// Real BLE pairing/bootstrap against the Luna Ultra (service BE80/81/82):
/// scan, connect, P-256 + AES-GCM handshake, approval on the camera display and
/// the encrypted Wi-Fi credential read.
/// </summary>
/// <remarks>
/// The conversation itself is <see cref="LunaBleSession"/>; this class owns the
/// WinRT transport, forwards the session's progress into the UI as an async
/// sequence and keeps the result (camera name, Wi-Fi credentials) for the caller.
/// </remarks>
public sealed class BleLunaPairingService : IPairingService
{
    private readonly string? _nameFilter;
    private readonly TimeSpan _scanTimeout;
    private readonly TimeSpan _approvalTimeout;

    public BleLunaPairingService(string? nameFilter = null, TimeSpan? scanTimeout = null, TimeSpan? approvalTimeout = null)
    {
        _nameFilter = nameFilter;
        // The camera stops advertising while its display sleeps, so give the user
        // time to wake it instead of failing after a few seconds.
        _scanTimeout = scanTimeout ?? TimeSpan.FromSeconds(30);
        // The camera shows its approval prompt on the touchscreen, so the user
        // needs time to tap it — well above the protocol's 20 s default.
        _approvalTimeout = approvalTimeout ?? TimeSpan.FromSeconds(90);
    }

    /// <summary>Set after a successful run; null while unpaired.</summary>
    public PairedCamera? PairedCamera { get; private set; }

    /// <summary>The credentials the camera handed over (SSID + AP password).</summary>
    public LunaWifiCredentials? Credentials { get; private set; }

    /// <summary>Receives the raw TX/RX frame trace; wire this to the UI log.</summary>
    public Action<string>? Trace { get; set; }

    public async IAsyncEnumerable<PairingProgress> PairAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        PairedCamera = null;
        Credentials = null;

        var progress = Channel.CreateUnbounded<PairingProgress>(
            new UnboundedChannelOptions { SingleReader = true, SingleWriter = false });

        await using var transport = new LunaWinRtBleTransport(_nameFilter, _scanTimeout, message => Trace?.Invoke(message));
        await using var session = new LunaBleSession(transport)
        {
            AuthorizationTimeoutMs = (int)_approvalTimeout.TotalMilliseconds,
        };
        session.OnProgress = (state, message) => progress.Writer.TryWrite(new PairingProgress(state, message));

        yield return new PairingProgress(PairingState.Scanning,
            _nameFilter is null
                ? Loc.T("Pair_Scanning")
                : Loc.F("Pair_ScanningFiltered", _nameFilter));

        // The session drives scan → connect → handshake → approval → credential read.
        var run = session.ReadWifiCredentialsAsync(cancellationToken);

        Exception? failure = null;
        LunaWifiCredentials? credentials = null;
        try
        {
            credentials = await run;
        }
        catch (Exception ex)
        {
            failure = ex;
        }

        progress.Writer.TryComplete();
        while (progress.Reader.TryRead(out var queued))
        {
            yield return queued;
        }

        if (failure is not null)
        {
            // Preserve the original stack and exception type (incl. cancellation).
            ExceptionDispatchInfo.Capture(failure).Throw();
        }

        Credentials = credentials!;
        PairedCamera = new PairedCamera(
            session.DeviceModel ?? transport.DeviceName ?? "Luna Ultra",
            SerialNumber: session.DeviceSerial,   // read from the camera's device info (option 15)
            WifiSsid: credentials!.Ssid);

        yield return new PairingProgress(PairingState.Paired,
            Loc.F("Pair_Paired",
                PairedCamera.Name,
                PairedCamera.SerialNumber ?? Loc.T("Pair_Unknown"),
                credentials.Ssid,
                credentials.Password.Length));
    }
}
