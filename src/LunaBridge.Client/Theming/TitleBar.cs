using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace LunaBridge.Client.Theming;

/// <summary>
/// Faerbt die Windows-Titelleiste des Fensters mit.
/// </summary>
/// <remarks>
/// Die Titelleiste zeichnet Windows, nicht WPF: sie folgt der Systemeinstellung und bleibt hell,
/// auch wenn die App im dunklen Design laeuft. Ueber der dunklen Flaeche sieht das aus wie ein
/// heller Rahmen um den dunklen Block. Die Einstellung gibt es seit Windows 10 1809
/// (Attribut 20), davor hiess sie 19 - beide werden versucht, ein Fehlschlag ist folgenlos.
/// </remarks>
internal static class TitleBar
{
    private const int UseImmersiveDarkMode = 20;
    private const int UseImmersiveDarkModeOld = 19;

    [DllImport("dwmapi.dll", PreserveSig = true)]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    public static void Apply(Window window, bool dark)
    {
        var handle = new WindowInteropHelper(window).Handle;
        if (handle == IntPtr.Zero) return;

        var value = dark ? 1 : 0;
        if (DwmSetWindowAttribute(handle, UseImmersiveDarkMode, ref value, sizeof(int)) != 0)
        {
            DwmSetWindowAttribute(handle, UseImmersiveDarkModeOld, ref value, sizeof(int));
        }
    }
}
