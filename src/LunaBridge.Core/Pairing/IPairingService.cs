namespace LunaBridge.Core.Pairing;

public enum PairingState
{
    Idle,
    Scanning,
    Found,
    Connecting,
    AwaitingCameraApproval,
    Authenticating,
    ReadingWifiCredentials,
    Paired,
    Failed,
}

public sealed record PairingProgress(PairingState State, string Message, int? Percent = null);

public sealed record PairedCamera(string Name, string? SerialNumber, string? WifiSsid);

/// <summary>
/// BLE pairing/bootstrap against the Luna Ultra (service BE80/81/82): scan,
/// connect, P-256 + AES-GCM handshake, camera approval, encrypted Wi-Fi
/// credential read. Implemented against WinRT in the client (needs `yes` hardware).
/// </summary>
public interface IPairingService
{
    IAsyncEnumerable<PairingProgress> PairAsync(CancellationToken cancellationToken = default);

    /// <summary>The camera from the last successful run; null while unpaired.</summary>
    PairedCamera? PairedCamera { get; }
}

/// <summary>
/// Simulates a full pairing run so the UI and settings flow can be built and
/// tested without the camera. Mirrors the real step sequence.
/// </summary>
public sealed class MockPairingService : IPairingService
{
    private readonly string _name;
    private readonly int _stepDelayMs;

    public MockPairingService(string name = "Luna Ultra (simuliert)", int stepDelayMs = 350)
    {
        _name = name;
        _stepDelayMs = stepDelayMs;
    }

    public async IAsyncEnumerable<PairingProgress> PairAsync(
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        (PairingState, string)[] steps =
        {
            (PairingState.Scanning, "Suche BLE-Geräte (Service BE80) …"),
            (PairingState.Found, $"Gefunden: {_name}"),
            (PairingState.Connecting, "Verbinde über Bluetooth LE …"),
            (PairingState.AwaitingCameraApproval, "Bitte die Verbindung am Kameradisplay bestätigen …"),
            (PairingState.Authenticating, "Schlüsselaustausch (P-256 / AES-GCM) …"),
            (PairingState.ReadingWifiCredentials, "Lese WLAN-Zugangsdaten (verschlüsselt) …"),
            (PairingState.Paired, "Verbunden. WLAN-Zugangsdaten liegen vor."),
        };

        foreach (var (state, message) in steps)
        {
            await Task.Delay(_stepDelayMs, cancellationToken);
            yield return new PairingProgress(state, message);
        }

        yield return new PairingProgress(PairingState.Paired,
            $"Paired: {_name} · SN LN0-SIM-0001 · WLAN {PairedCamera!.WifiSsid}");
    }

    public PairedCamera? PairedCamera { get; private set; } = new(
        "Luna Ultra (simuliert)", "LN0-SIM-0001", "Insta360 Luna Ultra.OSC");
}
