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
        "Hinweis: einmal manuell mit dem Kamera-WLAN verbinden (Windows-WLAN-Einstellungen) " +
        "oder in der Oberflaeche 'WLAN verbinden' druecken.";

    /// <summary>Die Zeile beim Start — mit Grund, Adapter und Hinweis.</summary>
    public static string Describe(WlanConnector.WlanConnectResult r) => r.Reason switch
    {
        WlanConnector.WlanConnectReason.AlreadyConnected =>
            $"'{r.Ssid}' ist auf '{r.InterfaceName}' bereits verbunden.",
        WlanConnector.WlanConnectReason.Connected =>
            $"'{r.Ssid}' auf '{r.InterfaceName}' verbunden " +
            string.Create(CultureInfo.InvariantCulture, $"({r.Elapsed.TotalSeconds:0.0} s, Profil '{r.Profile}')."),
        WlanConnector.WlanConnectReason.NoProfile =>
            $"WARNUNG: kein gespeichertes Windows-Profil '{r.Profile}' (Adapter '{r.InterfaceName}'). " +
            $"Gespeichert sind: {r.Detail}. {Hint}",
        WlanConnector.WlanConnectReason.NoInterface =>
            $"WARNUNG: keine WLAN-Schnittstelle fuer den Join (gefunden: {r.Detail ?? "keine"}). {Hint}",
        WlanConnector.WlanConnectReason.Timeout =>
            $"WARNUNG: '{r.Ssid}' nach {Fmt(r.Elapsed)} s nicht verbunden " +
            $"(Adapter '{r.InterfaceName}'). {Hint}",
        _ =>
            $"WARNUNG: Verbindung nicht moeglich ({r.Reason}) - {r.Detail}. {Hint}",
    };

    /// <summary>Die gedraengte Fassung fuer Wiederholungen: ein Grund, kein Hinweis.</summary>
    public static string Shorten(WlanConnector.WlanConnectResult r) => r.Reason switch
    {
        WlanConnector.WlanConnectReason.NoProfile =>
            $"kein gespeichertes Windows-Profil '{r.Profile}' (Adapter '{r.InterfaceName}')",
        WlanConnector.WlanConnectReason.NoInterface =>
            $"keine WLAN-Schnittstelle fuer den Join (gefunden: {r.Detail ?? "keine"})",
        WlanConnector.WlanConnectReason.Timeout =>
            $"'{r.Ssid}' nach {Fmt(r.Elapsed)} s nicht verbunden (Adapter '{r.InterfaceName}')",
        _ => $"Verbindung nicht moeglich ({r.Reason}) - {r.Detail}",
    };
}
