using LunaBridge.Core.Pairing;

namespace LunaBridge.Client;

/// <summary>
/// Real BLE pairing/bootstrap against the Luna Ultra (service BE80/81/82).
///
/// NOT IMPLEMENTED YET — this is Phase 1 and needs the camera present. The
/// sequence to port (from diamondfsd/luna-ai-cut, MIT):
///   1. BluetoothLEAdvertisementWatcher filtered on service BE80;
///      the short name ends in the camera serial suffix.
///   2. GATT connect; subscribe notifications on BE82, write on BE81
///      (ATT write-with-response, <= 206 bytes per write).
///   3. UCD2 init handshake; P-256 key agreement; AES-GCM (scheme 3) unlock.
///   4. Authorization check (cmd 39); the camera shows an approval prompt on its
///      own display on first connect.
///   5. Read the encrypted Wi-Fi credentials (SSID + password).
///
/// WinRT APIs (Windows.Devices.Bluetooth.*) are available because the client
/// targets net8.0-windows10.0.19041.0.
/// </summary>
public sealed class BleLunaPairingService : IPairingService
{
    public async IAsyncEnumerable<PairingProgress> PairAsync(
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        yield return new PairingProgress(PairingState.Failed,
            "BLE-Pairing ist noch nicht implementiert (Phase 1, benötigt die Kamera).");
        await Task.CompletedTask;
    }
}
