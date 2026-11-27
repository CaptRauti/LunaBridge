namespace LunaBridge.Core.Pairing;

/// <summary>
/// Thrown when a device that advertises the Luna BLE service answers the GATT
/// setup but never sends a UCD2 frame — it is a different member of the Insta360
/// family (for example the second Luna unit), not the camera.
/// </summary>
public sealed class LunaBleNotACameraException : IOException
{
    public LunaBleNotACameraException(string message)
        : base(message)
    {
    }
}
