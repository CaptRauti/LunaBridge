using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using LunaBridge.Client.Localization;

namespace LunaBridge.Client.Layout;

/// <summary>Ein Eintrag der Oberflaechenauswahl; <see cref="LabelKey"/> zeigt ins Sprachwörterbuch.</summary>
public sealed record LayoutOption(string Code, string LabelKey);

/// <summary>
/// Die Abschnitte des Hauptfensters, die je nach Oberflaeche wandern.
/// </summary>
/// <remarks>
/// Jeder Abschnitt hat genau ein Feld, und jeder Abschnitt kommt im Fenster genau einmal vor. Die
/// Aufnahmeplaetze sind <c>AssistantLeft</c> (links unter der Vorschau) sowie die vier Reiter
/// (<c>TabCameraHost</c> usw.). <c>ServicePanel</c> ist der Aufklapper unten.
/// </remarks>
public sealed record LayoutParts
{
    public required Grid Root { get; init; }

    /// <summary>Linke Spalte: Vorschau und die Griffe, die man mit Blick darauf braucht.</summary>
    public required Grid AssistantLeft { get; init; }

    public required TabControl SideTabs { get; init; }

    public required Panel TabCameraHost { get; init; }

    public required Panel TabImageHost { get; init; }

    public required Panel TabStatusHost { get; init; }

    public required Panel TabLogHost { get; init; }

    /// <summary>Der Aufklapper "Dienste und Verbindung" ganz unten.</summary>
    public required Expander ServicePanel { get; init; }

    public required FrameworkElement PreviewCard { get; init; }

    public required FrameworkElement CameraBar { get; init; }

    public required FrameworkElement GimbalCard { get; init; }

    public required FrameworkElement TrackCard { get; init; }

    public required FrameworkElement PresetCard { get; init; }

    public required FrameworkElement ImageCard { get; init; }

    public required FrameworkElement StatusCard { get; init; }

    public required FrameworkElement LogCard { get; init; }
}

/// <summary>
/// Anordnung der Oberflaeche: Assistent, Cockpit oder Studio.
/// </summary>
/// <remarks>
/// Alle drei zeigen dieselben Bedienelemente - es wandern nur die grossen Abschnitte. Der Aufbau
/// ist immer gleich: links die Vorschau mit ihrer Bedienung, rechts die Reiter mit allem, was man
/// nicht am Bild einstellt, und ganz unten zugeklappt die Diensteinrichtung. Die drei Oberflaechen
/// unterscheiden sich darin, WIE VIEL links stehen darf: der Assistent zeigt Kamera-Leiste und
/// Kopfsteuerung unter dem Bild, Cockpit laesst nur die Aufnahme dort, Studio nur das Bild - die
/// uebrigen Griffe liegen dann im Reiter "Kamera", und die Dienste sind offen.
/// Dadurch bleiben saemtliche <c>x:Name</c>-Verweise des Code-Behind gueltig, und es gibt keine
/// zweite Fassung der Bedienlogik zu pflegen. Diese Datei ist die einzige Stelle, die Zellen vergibt.
/// </remarks>
public static class Layouts
{
    public const string Default = "assistant";

    private static readonly string[] Supported = { "assistant", "cockpit", "studio" };

    /// <summary>Auswahl fuer die Kopfzeile; der Text kommt aus dem Sprachwörterbuch.</summary>
    public static IReadOnlyList<LayoutOption> All { get; } = new[]
    {
        new LayoutOption("assistant", "Layout_Assistant"),
        new LayoutOption("cockpit", "Layout_Cockpit"),
        new LayoutOption("studio", "Layout_Studio"),
    };

    /// <summary>Akzeptiert "Assistent", "cockpit" usw. und faellt bei Unbekanntem auf den Standard zurueck.</summary>
    public static string Normalize(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return Default;
        var head = code.Trim().ToLowerInvariant();
        return head switch
        {
            "assistent" => "assistant",
            _ => Array.IndexOf(Supported, head) >= 0 ? head : Default,
        };
    }

    /// <summary>Stellt die gewaehlte Anordnung her.</summary>
    public static void Apply(string? code, LayoutParts parts)
    {
        var layout = Normalize(code);

        // Erst alles abhaengen: ein Element kann nur an einer Stelle der Struktur leben, und die
        // Zellen werden gleich neu vergeben.
        Detach(parts.PreviewCard);
        Detach(parts.CameraBar);
        Detach(parts.GimbalCard);
        Detach(parts.TrackCard);
        Detach(parts.PresetCard);
        Detach(parts.ImageCard);
        Detach(parts.StatusCard);
        Detach(parts.LogCard);

        // Die Trenner der letzten Anordnung gehoeren zur Zelle, nicht zum Abschnitt: sie werden
        // hier mit weggeraeumt, sonst sammelte sich bei jedem Wechsel ein weiterer an.
        foreach (var splitter in parts.AssistantLeft.Children.OfType<GridSplitter>().ToList())
        {
            parts.AssistantLeft.Children.Remove(splitter);
        }

        parts.AssistantLeft.RowDefinitions.Clear();
        parts.AssistantLeft.ColumnDefinitions.Clear();
        parts.AssistantLeft.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        switch (layout)
        {
            // Cockpit: Bild und Aufnahme links, alles Weitere im Reiter. Die Dienste stehen offen,
            // weil hier ohnehin Platz dafuer ist.
            case "cockpit":
                Row(parts.AssistantLeft, 1.0, 0, 0);
                Put(parts.AssistantLeft, parts.PreviewCard, 0, 0, new Thickness(0));
                Divider(parts.AssistantLeft, 1);
                Put(parts.AssistantLeft, parts.CameraBar, 2, 0, new Thickness(0));
                Fill(parts.TabCameraHost, parts.GimbalCard, parts.TrackCard, parts.PresetCard);
                parts.ServicePanel.IsExpanded = true;
                break;

            // Studio: nur das Bild links in voller Hoehe - die ganze Bedienung liegt rechts.
            case "studio":
                Row(parts.AssistantLeft, 1.0);
                Put(parts.AssistantLeft, parts.PreviewCard, 0, 0, new Thickness(0));
                Fill(parts.TabCameraHost, parts.CameraBar, parts.GimbalCard, parts.TrackCard, parts.PresetCard);
                parts.ServicePanel.IsExpanded = true;
                break;

            // Assistent (Standard): Bild, darunter die Aufnahme und die Kopfsteuerung. Die Dienste
            // sind zugeklappt, damit die Arbeitsflaeche ohne Rollen auskommt.
            default:
                Row(parts.AssistantLeft, 1.0, 0, 0, 0, 0);
                Put(parts.AssistantLeft, parts.PreviewCard, 0, 0, new Thickness(0));
                Divider(parts.AssistantLeft, 1);
                Put(parts.AssistantLeft, parts.CameraBar, 2, 0, new Thickness(0));
                Divider(parts.AssistantLeft, 3);
                Put(parts.AssistantLeft, parts.GimbalCard, 4, 0, new Thickness(0));
                Fill(parts.TabCameraHost, parts.TrackCard, parts.PresetCard);
                parts.ServicePanel.IsExpanded = false;
                break;
        }

        Fill(parts.TabImageHost, parts.ImageCard);
        Fill(parts.TabStatusHost, parts.StatusCard);
        Fill(parts.TabLogHost, parts.LogCard);
    }

    private static void Column(Grid grid, params double[] shares)
    {
        foreach (var share in shares)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(share, GridUnitType.Star) });
        }
    }

    private static void Row(Grid grid, params double[] shares)
    {
        foreach (var share in shares)
        {
            // 0 bedeutet: diese Zeile richtet sich nach ihrem Inhalt (leer = keine Hoehe).
            grid.RowDefinitions.Add(share <= 0
                ? new RowDefinition { Height = GridLength.Auto }
                : new RowDefinition { Height = new GridLength(share, GridUnitType.Star) });
        }
    }

    /// <summary>
    /// Ein greifbarer Trenner zwischen zwei Zeilen der linken Spalte. Er ist durchsichtig — in der
    /// ruhigen Flaeche soll kein Strich stehen —, zeigt aber beim Ueberfahren den Groessencursor:
    /// ohne den findet man ihn nicht. Die Zeilenhoehen merkt sich das Hauptfenster beim Ziehen.
    /// </summary>
    private static void Divider(Grid parent, int row)
    {
        var splitter = new GridSplitter
        {
            Height = 8,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Center,
            Background = Brushes.Transparent,
            ResizeDirection = GridResizeDirection.Rows,
            ResizeBehavior = GridResizeBehavior.PreviousAndNext,
            Cursor = Cursors.SizeNS,
            ToolTip = Loc.T("Splitter_Hint"),
        };

        // Ein GridSplitter ruehrt Stern-Zeilen nicht an: er zoege nur an der Nachbarzeile und
        // quetschte sie auf null. Vor dem Ziehen beide Nachbarzeilen auf ihre Ist-Hoehe festlegen,
        // danach verteilt er die Bewegung gleichmaessig auf beide.
        splitter.DragStarted += (_, _) => PinRows(parent, row - 1, row + 1);

        Grid.SetRow(splitter, row);
        Grid.SetColumn(splitter, 0);
        parent.Children.Add(splitter);
    }

    /// <summary>
    /// Die genannten Zeilen auf ihre aktuelle Hoehe festnageln (aus Stern/Auto wird eine feste
    /// Hoehe). Nur so kann ein <see cref="GridSplitter"/> sie ueberhaupt veraendern.
    /// </summary>
    private static void PinRows(Grid grid, params int[] rows)
    {
        foreach (var r in rows)
        {
            if (r < 0 || r >= grid.RowDefinitions.Count) continue;
            var def = grid.RowDefinitions[r];
            if (def.Height.IsAbsolute) continue;
            def.Height = new GridLength(Math.Max(def.ActualHeight, def.MinHeight));
        }
    }

    private static void Put(Grid parent, FrameworkElement element, int row, int column, Thickness margin)
    {
        Grid.SetRow(element, row);
        Grid.SetColumn(element, column);
        Grid.SetRowSpan(element, 1);
        Grid.SetColumnSpan(element, 1);
        element.Margin = margin;
        if (!parent.Children.Contains(element)) parent.Children.Add(element);

        // Eine Zeile darf beim Ziehen nicht auf null schrumpfen: sonst verschwindet der Abschnitt
        // unter dem Griff spurlos. Die Mindesthoehe des Abschnitts ist auch die der Zeile.
        if (row >= 0 && row < parent.RowDefinitions.Count)
        {
            parent.RowDefinitions[row].MinHeight = double.IsNaN(element.MinHeight) ? 120 : element.MinHeight;
        }
    }

    /// <summary>Host mit genau diesen Kindern in dieser Reihenfolge fuellen.</summary>
    private static void Fill(Panel host, params FrameworkElement[] children)
    {
        host.Children.Clear();
        foreach (var child in children) host.Children.Add(child);
    }

    /// <summary>
    /// Haengt ein Element von seiner jeweiligen Mutter ab — gleich welcher. Beim Umbau wechseln
    /// Abschnitte zwischen der linken Spalte, den Reitern und dem Aufklapper; ein Element mit zwei
    /// Muettern wirft zur Laufzeit.
    /// </summary>
    private static void Detach(FrameworkElement element)
    {
        switch (element.Parent)
        {
            case Panel panel:
                panel.Children.Remove(element);
                break;
            case Decorator decorator:
                decorator.Child = null;
                break;
            case ContentControl content:
                content.Content = null;
                break;
            case ItemsControl items:
                items.Items.Remove(element);
                break;
        }
    }
}
