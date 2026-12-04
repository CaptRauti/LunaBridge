namespace LunaBridge.Core.Networking;

/// <summary>
/// Ergebnis eines Join-Versuchs, so wie die Protokollzeile sie braucht. <see cref="Ok"/> sagt, ob
/// die Verbindung steht; bei einem Fehlschlag traegt <see cref="Full"/> die Zeile mit Hinweis und
/// <see cref="Short"/> die gedraengte Fassung fuer Wiederholungen.
/// </summary>
public sealed record WlanJoinOutcome(bool Ok, string Full, string Short)
{
    /// <summary>Verbunden (oder schon verbunden) — nichts zu melden.</summary>
    public static readonly WlanJoinOutcome Done = new(true, "", "");

    public static WlanJoinOutcome Failed(string full, string short_) => new(false, full, short_);

    /// <summary>Aus einem netsh-Ergebnis die beiden Fassungen bauen.</summary>
    public static WlanJoinOutcome From(WlanConnector.WlanConnectResult r) =>
        r.Ok ? new WlanJoinOutcome(true, WlanConnectMessages.Describe(r), "")
             : new WlanJoinOutcome(false, WlanConnectMessages.Describe(r), WlanConnectMessages.Shorten(r));
}

/// <summary>
/// Wiederholt den Join des gespeicherten Kamera-WLANs im Betrieb.
///
/// Warum: beim Start versucht es der Dienst einmal — wer die Kamera aber erst danach einschaltet,
/// wartete bisher vergeblich (Windows verbindet nicht von selbst, und der Anwender musste in die
/// Windows-WLAN-Einstellungen). Die Schleife laeuft deshalb weiter und versucht es alle
/// <see cref="RunAsync"/>-Sekunden erneut, aber nur solange der Steuerkanal nicht steht: laeuft
/// das Bild, wird nichts angefasst und nichts geschrieben.
///
/// Bewusst ein eigener Typ: die Schleife ist hier ohne netsh und ohne Kamera testbar (echte
/// Delegate, kurzes Intervall), und der Dienst bleibt die duenne Verdrahtung.
/// </summary>
public static class WlanAutoRetry
{
    /// <summary>Vorgabe des Dienstes: jede Minute nachsehen, solange kein Bild ankommt.</summary>
    public static readonly TimeSpan DefaultInterval = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Läuft, bis <paramref name="token"/> abgebrochen wird.
    /// Wiederholung ab (dann kehrt die Methode sofort zurueck, wie <c>--no-wlan</c>).
    /// </summary>
    /// <param name="interval">Abstand zwischen zwei Versuchen.</param>
    /// <param name="join">Der eigentliche Join-Versuch (eine netsh-Runde).</param>
    /// <param name="linkIsUp">Steht die Verbindung zur Kamera? Dann wird nicht gejoint.</param>
    /// <param name="log">Wird pro Fehlschlag aufgerufen: (Nummer im laufenden Fehlversuch, Ergebnis).</param>
    public static async Task RunAsync(
        TimeSpan interval,
        Func<CancellationToken, Task<WlanJoinOutcome>> join,
        Func<bool> linkIsUp,
        Action<int, WlanJoinOutcome> log,
        CancellationToken token)
    {
        if (interval <= TimeSpan.Zero || token.IsCancellationRequested) return;

        var streak = 0;
        while (!token.IsCancellationRequested)
        {
            try { await Task.Delay(interval, token); }
            catch (OperationCanceledException) { return; }

            // Steht die Verbindung, ist nichts zu tun: kein netsh, keine Zeile. Der Zaehler faellt
            // zurueck, damit der naechste Fehlversuch wieder als "erster" den Hinweis traegt.
            if (linkIsUp()) { streak = 0; continue; }

            WlanJoinOutcome outcome;
            try
            {
                outcome = await join(token);
            }
            catch (OperationCanceledException) { return; }
            catch (Exception ex)
            {
                outcome = WlanJoinOutcome.Failed($"WARNING: {ex.Message}", ex.Message);
            }

            if (outcome.Ok || outcome.Full.Length == 0) { streak = 0; continue; }

            streak++;
            log(streak, outcome);
        }
    }
}
