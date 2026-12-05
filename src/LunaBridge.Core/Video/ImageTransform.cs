namespace LunaBridge.Core.Video;

/// <summary>
/// Die Geometrie des fertigen Bildes: 180°-Drehung (Ueberkopf-/Galgenmontage) und/oder
/// horizontale Spiegelung. Bewusst ein eigener Typ und nicht zwei lose <c>bool</c>:
///
/// * Die <b>Filterkette</b> und die <b>Bedienachsen</b> haengen beide an derselben Geometrie.
///   Zwei Flags an zwei Stellen hiessen: irgendwann dreht das Bild, aber der Pan-Regler laeuft
///   noch andersherum — und niemand sieht, welche der beiden Stellen recht hat.
/// * Die Kombination ist rechenbar, nicht ausprobierbar: eine 180°-Drehung ist
///   <c>hflip</c>+<c>vflip</c>, und eine Spiegelung obendrauf hebt das <c>hflip</c> wieder auf.
///   Beides zusammen ist deshalb genau eine vertikale Spiegelung (<c>vflip</c>) — ein Filter
///   statt drei.
/// </summary>
public readonly record struct ImageTransform(bool Flip180, bool Mirror)
{
    public static ImageTransform None => default;

    /// <summary>Geometrie aus der Statuszeile des Dienstes ("flip180", "mirror", "flip180+mirror").</summary>
    public static ImageTransform FromPipelineDescription(string? describe)
    {
        if (string.IsNullOrEmpty(describe)) return None;
        bool flip = false, mirror = false;
        foreach (var part in describe.Split('+', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part.Equals("flip180", StringComparison.OrdinalIgnoreCase)) flip = true;
            else if (part.Equals("mirror", StringComparison.OrdinalIgnoreCase)) mirror = true;
        }
        return new ImageTransform(flip, mirror);
    }

    /// <summary>Die ffmpeg-Filter fuer diese Geometrie — leer, wenn nichts zu tun ist.</summary>
    public string Filters() => (Flip180, Mirror) switch
    {
        (true, true) => "vflip",            // 180° + Spiegel = vertikale Spiegelung
        (true, false) => "hflip,vflip",     // echte Drehung, keine Achsenspiegelung
        (false, true) => "hflip",
        _ => "",
    };

    /// <summary>Der Text, den die Statuszeile fuehrt ("flip180", "mirror", "flip180+mirror" oder "off").</summary>
    public string Describe() => (Flip180, Mirror) switch
    {
        (true, true) => "flip180+mirror",
        (true, false) => "flip180",
        (false, true) => "mirror",
        _ => "off",
    };

    /// <summary>
    /// Vorzeichen der Bedienachsen, wie sie der Bediener AM BILD sieht. Am gedrehten Bild
    /// laeuft jede Bewegung andersherum: bei 180° kehren sich beide Achsen um, bei reiner
    /// Spiegelung nur die Querachse (Yaw). Ohne das schoebe der Bediener den Regler nach rechts
    /// und die Person im Bild wanderte nach links — die haeufigste Beschwerde bei
    /// Ueberkopfmontage.
    /// </summary>
    public (int Yaw, int Pitch) OperatorSigns
        => (Flip180 || Mirror ? -1 : 1, Flip180 ? -1 : 1);

    /// <summary>Wendet die Achsen-Vorzeichen auf einen Sollwert an (nur Bedienung, nie die Ruecklesung).</summary>
    public (double Yaw, double Pitch) ApplyOperatorAxes(double yaw, double pitch)
    {
        var (sy, sp) = OperatorSigns;
        return (sy * yaw, sp * pitch);
    }
}
