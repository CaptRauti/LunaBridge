using System.Globalization;

namespace LunaBridge.Core.Networking;

/// <summary>
/// Die Textzeilen, die der Dienst zum WLAN-Join ins Protokoll schreibt.
///
/// Sie stehen hier und nicht im Dienst, weil sie in der Bedienungsanleitung zitiert werden und
/// deshalb getestet werden muessen: <see cref="Describe"/> ist die Zeile beim Start (mit dem
/// Hinweis, was der Anwender tun kann), <see cref="Shorten"/> die gedraengte Fassung fuer die
/// Wiederholung im Betrieb — sie wiederholt die Anleitung naemlich nicht jede Minute.
///
/// Grundsaetze, die aus dem Projekt stammen: kein Passwort, kein Klartext-Geheimnis, und der
/// Anwender liest den Grund, nicht den netsh-Rueckgabetext (der steht nur in <c>Detail</c>).
/// </summary>
public static class WlanConnectMessages
{
    /// <summary>
    /// Sekunden fuer die Protokollzeile. Invariant, weil die Anleitung "(0.8 s)" zitiert und die
    /// Zeile auf einem deutschen Windows sonst "0,8 s" hiesse - Tests und Doku sollen dasselbe sehen.
    /// </summary>
    private static string Fmt(TimeSpan t) =>
        t.TotalSeconds.ToString("0", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Was der Anwender tun kann, wenn der Join scheitert.</summary>
    public const string Hint =
        "Note: connect once manually to the camera WLAN (Windows WLAN settings) " +
        "or press the WLAN connect button in the UI.";

    /// <summary>Die Zeile beim Start — mit Grund, Adapter und Hinweis.</summary>
    public static string Describe(WlanConnector.WlanConnectResult r) => r.Reason switch
    {
        WlanConnector.WlanConnectReason.AlreadyConnected =>
            $"'{r.Ssid}' is already connected on '{r.InterfaceName}'.",
        WlanConnector.WlanConnectReason.Connected =>
            $"'{r.Ssid}' connected on '{r.InterfaceName}' " +
            string.Create(CultureInfo.InvariantCulture, $"({r.Elapsed.TotalSeconds:0.0} s, profile '{r.Profile}')."),
        WlanConnector.WlanConnectReason.NoProfile =>
            $"WARNING: no saved Windows profile '{r.Profile}' (adapter '{r.InterfaceName}'). " +
            $"saved: {r.Detail}. {Hint}",
        WlanConnector.WlanConnectReason.NoInterface =>
            $"WARNING: no WLAN interface for the join (found: {r.Detail ?? "none"}). {Hint}",
        WlanConnector.WlanConnectReason.Timeout =>
            $"WARNING: '{r.Ssid}' not connected after {Fmt(r.Elapsed)} s " +
            $"(adapter '{r.InterfaceName}'). {Hint}",
        _ =>
            $"WARNING: connection not possible ({r.Reason}) - {r.Detail}. {Hint}",
    };

    /// <summary>Die gedraengte Fassung fuer Wiederholungen: ein Grund, kein Hinweis.</summary>
    public static string Shorten(WlanConnector.WlanConnectResult r) => r.Reason switch
    {
        WlanConnector.WlanConnectReason.NoProfile =>
            $"no saved Windows profile '{r.Profile}' (adapter '{r.InterfaceName}')",
        WlanConnector.WlanConnectReason.NoInterface =>
            $"no WLAN interface for the join (found: {r.Detail ?? "none"})",
        WlanConnector.WlanConnectReason.Timeout =>
            $"'{r.Ssid}' not connected after {Fmt(r.Elapsed)} s (adapter '{r.InterfaceName}')",
        _ => $"connection not possible ({r.Reason}) - {r.Detail}",
    };
}
