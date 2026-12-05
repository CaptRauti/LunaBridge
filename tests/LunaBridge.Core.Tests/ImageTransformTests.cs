using LunaBridge.Core.Video;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// Die Bild-Geometrie (180°-Drehung / Spiegelung) ist mehr als ein Filter: sie bestimmt auch, wie
/// sich die Bedienachsen fuer den Bediener anfuehlen. Diese Tests halten beide Wirkungen
/// zusammen — wer nur die Filterkette aendert, faellt hier auf.
/// </summary>
public class ImageTransformTests
{
    [Fact]
    public void Nothing_is_done_without_a_geometry()
    {
        var t = ImageTransform.None;
        Assert.Equal("", t.Filters());
        Assert.Equal("off", t.Describe());
        Assert.Equal((1, 1), t.OperatorSigns);
    }

    [Fact]
    public void Flip180_is_a_rotation_not_an_axis_mirror()
    {
        var t = new ImageTransform(Flip180: true, Mirror: false);
        // 180° heisst hflip UND vflip - ein einzelnes vflip waere eine Achsenspiegelung und im Bild
        // sofort als falsch zu erkennen (Text spiegelverkehrt).
        Assert.Equal("hflip,vflip", t.Filters());
        Assert.Equal("flip180", t.Describe());
        Assert.Equal((-1, -1), t.OperatorSigns);
    }

    [Fact]
    public void Mirror_only_turns_the_cross_axis_around()
    {
        var t = new ImageTransform(Flip180: false, Mirror: true);
        Assert.Equal("hflip", t.Filters());
        Assert.Equal("mirror", t.Describe());
        // Hoch/runter bleibt wie es ist, nur links/rechts dreht sich um.
        Assert.Equal((-1, 1), t.OperatorSigns);
    }

    [Fact]
    public void Flip_and_mirror_together_are_one_vertical_mirror()
    {
        var t = new ImageTransform(Flip180: true, Mirror: true);
        // 180° (hflip+vflip) plus hflip hebt das hflip auf - ein Filter statt drei.
        Assert.Equal("vflip", t.Filters());
        Assert.Equal("flip180+mirror", t.Describe());
        Assert.Equal((-1, -1), t.OperatorSigns);
    }

    [Theory]
    [InlineData(null, false, false)]
    [InlineData("", false, false)]
    [InlineData("off", false, false)]
    [InlineData("flip180", true, false)]
    [InlineData("mirror", false, true)]
    [InlineData("flip180+mirror", true, true)]
    [InlineData("upscale=cuda(lanczos)+hwdec=cuda+flip180", true, false)]
    [InlineData("upscale=cpu(lanczos)+mirror+sharpen=cas", false, true)]
    public void Pipeline_description_round_trips(string? describe, bool flip, bool mirror)
    {
        var t = ImageTransform.FromPipelineDescription(describe);
        Assert.Equal(flip, t.Flip180);
        Assert.Equal(mirror, t.Mirror);
    }

    [Fact]
    public void The_status_line_of_the_service_is_what_the_client_parses()
    {
        // Der Client kennt die Geometrie nur aus der Statuszeile - die beiden Schreibweisen muessen
        // deshalb zusammenpassen (Describe schreibt, FromPipelineDescription liest).
        var options = VideoPipelineOptions.Default with { Flip180 = true, Mirror = true };
        var parsed = ImageTransform.FromPipelineDescription(options.Describe());
        Assert.Equal(new ImageTransform(true, true), parsed);
        Assert.Equal(options.Transform, parsed);
    }

    [Fact]
    public void Operator_axes_follow_the_picture_the_operator_sees()
    {
        var flipped = new ImageTransform(Flip180: true, Mirror: false);
        Assert.Equal((-30, 12), flipped.ApplyOperatorAxes(30, -12));

        var mirrored = new ImageTransform(Flip180: false, Mirror: true);
        Assert.Equal((-30, -12), mirrored.ApplyOperatorAxes(30, -12));

        Assert.Equal((30, -12), ImageTransform.None.ApplyOperatorAxes(30, -12));
    }
}
