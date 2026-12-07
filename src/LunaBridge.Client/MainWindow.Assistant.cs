using System.Windows.Media;
using LunaBridge.Client.Localization;

namespace LunaBridge.Client;

/// <summary>
/// Die Zustandszeile der Arbeitsflaeche: ein Satz Klartext und daneben derselbe Zustand als Chips.
/// </summary>
/// <remarks>
/// Diese Datei zeigt nur an, sie steuert nichts. Die Kamera-Karten und die drei grossen Griffe des
/// ersten Entwurfs sind entfallen: Aufnahme, Zentrieren und der Kamerawechsel liessen sich dort ein
/// zweites Mal ausloesen, und die Bedienung lag ueber das ganze Fenster verteilt. Jetzt gibt es je
/// Handlung genau ein Bedienelement (Leiste unter der Vorschau), und der Zustand steht in einer
/// Zeile statt in einer Karte, die ein Drittel des Fensters fuellte.
/// </remarks>
public partial class MainWindow
{
    /// <summary>Laeuft gerade eine Aufnahme? Die Quelle ist die Meldung der Kamera, nicht der eigene Wunsch.</summary>
    private bool _capturing;

    /// <summary>
    /// Zustandszeile auffrischen. Wird im Sekundentakt gerufen, deshalb liest sie dieselben Werte,
    /// die die Statuskarte im Reiter "Diagnose" ohnehin setzt - eine Quelle, zwei Darstellungen.
    /// </summary>
    private void UpdateAssistantSurface()
    {
        if (!_ready) return;

        var cam = _cameras[_selected];

        // Drei Faelle, drei Saetze: Bild laeuft, Kanal steht aber Bild fehlt, kein Kanal.
        HelloText.Text = cam.Status is { Fps: > 0 } s
            ? Loc.F("Hello_Ready", cam.Label, $"{s.Width}×{s.Height}")
            : cam.Client.IsConnected
                ? Loc.F("Hello_Linked", cam.Label)
                : Loc.F("Hello_Idle", cam.Label);

        ChipService.Text = ServiceValue.Text;
        ChipLink.Text = LinkValue.Text;
        ChipStream.Text = StreamValue.Text;
        ChipNdi.Text = NdiValue.Text;
        ChipAdapter.Text = AdapterValue.Text;
    }

    /// <summary>Farbwert aus dem aktuellen Farbwörterbuch; fehlt er, bleibt der Text lesbar.</summary>
    private Brush Token(string key) => TryFindResource(key) as Brush ?? Brushes.Gray;
}
