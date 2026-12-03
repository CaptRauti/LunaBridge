using LunaBridge.Core.Protocol;
using Xunit;

namespace LunaBridge.Core.Tests;

/// <summary>
/// The image settings page (cmd 9 <c>SET_PHOTOGRAPHY_OPTIONS</c> / cmd 10 GET): exposure program, ISO,
/// shutter, EV, white balance, filter, colour, sharpness, AF and metering.
/// </summary>
/// <remarks>
/// Every expected byte here is derived from the documented option map of the official app on firmware
/// 1.1.15, not from our own encoder:
/// <list type="bullet">
/// <item><c>OpenInstaCine/handbook/src/content/docs/protocol/commands.md</c> - the option type numbers
/// (6 sharpness, 7 EV, 18 filter, 21 exposure, 24 ISO ceiling, 35 colour, 39 kelvin, 46 metering,
/// 93 AF, 104 filter strength) and their wire shapes (7 = <b>sint32</b> tenths, 39/35/6/93/46/104 =
/// varint, 21 = nested <c>ExposureOptions</c>),</item>
/// <item><c>OpenInstaCine/docs/research/luna-command-catalog.md</c> - the nested field numbers
/// (<c>1 program, 2 iso, 3 shutter_speed</c> in seconds) and the app's habit of always writing
/// <c>[21, 24, 100]</c>,</item>
/// <item><c>.../devices/luna-ultra/settings.md</c> and <c>luna-fw-1.1.15-verification.md</c> - the
/// measured traps: manual + ISO must drop type 24 (otherwise the camera turns program 3 into 2 and
/// drops the ISO), a GET of type 13 clobbers kelvin 39, and the sentinel <c>24 = 4294964096</c> means
/// "no ceiling",</item>
/// <item><c>OpenInstaCine/tools/luna_wire.py</c> - the SET/GET asymmetry of the type list (packed on
/// SET, unpacked on GET), the same rule the zoom tests pin down.</item>
/// </list>
/// If one of these fails, the wire format drifted - not the test.
/// </remarks>
public class LunaImageSettingsTests
{
    /// <summary>The packed type list of a page with the ISO ceiling (11 types, as the app writes them).</summary>
    private const string TypesWithCeiling = "0A0B151807271268062E5D2364";

    /// <summary>The same list without type 24 - the shape measured for manual exposure with an ISO.</summary>
    private const string TypesWithoutCeiling = "0A0A1507271268062E5D2364";

    /// <summary>0.02 s = 1/50, the shutter used in the reference page.</summary>
    private const string Double1Over50 = "7B14AE47E17A943F";

    [Fact]
    public void SetBodyStartsWithThePackedTypeListOfTheApp()
    {
        var body = Convert.ToHexString(LunaImageOptions.SetBody(new ImageSettings()));

        Assert.StartsWith(TypesWithCeiling, body);
        Assert.EndsWith("1807", body); // function mode 7 = normal video
    }

    /// <summary>
    /// The whole reference page, byte for byte, hand-derived from the option map: <b>ISO priority</b> at
    /// ISO 800 (shutter automatic), +0.3 EV, everything else at its default. Type 24 is absent from the
    /// list <b>and</b> from the nested message - that is the measured rule for a fixed ISO. This is the
    /// page the GUI sends when the operator switches to Pro and picks an ISO; it is the one shape the
    /// camera answers by naming type 21 in its success list.
    /// </summary>
    [Fact]
    public void IsoPriorityPageMatchesTheHandDerivedBytes()
    {
        var settings = new ImageSettings(
            Program: ExposureProgram.IsoPriority, Iso: 800, EvTenths: 3);

        var expected =
            TypesWithoutCeiling +          // 0A 0A <10 types>
            "121E" +                       // field 2, 30 bytes of PhotographyOptions
            "AA0105" +                     //   field 21 (nested ExposureOptions), 5 bytes
            "080110A006" +                 //     program 1, iso 800 - no shutter: the camera picks it
            "3806" +                       //   field 7 (EV) sint32 zigzag(+3)
            "B80200" +                     //   field 39 kelvin 0 = Auto
            "900100" +                     //   field 18 filter 0
            "C00600" +                     //   field 104 filter strength 0
            "3001" +                       //   field 6 sharpness 1
            "F00200" +                     //   field 46 metering 0 = Matrix
            "E80503" +                     //   field 93 AF mode 3 = AF-C
            "980201" +                     //   field 35 colour mode 1 = Standard
            "1807";                        // field 3 function mode 7

        Assert.Equal(expected, Convert.ToHexString(LunaImageOptions.SetBody(settings)));
    }

    [Fact]
    public void IsoPriorityWithIsoDropsTheIsoCeilingEntirely()
    {
        var body = Convert.ToHexString(LunaImageOptions.SetBody(
            new ImageSettings(Program: ExposureProgram.IsoPriority, Iso: 800, IsoCeiling: 3200)));

        Assert.StartsWith(TypesWithoutCeiling, body);
        Assert.DoesNotContain("C001", body); // field 24 tag (0xC0 0x01) - not even as a zero
        Assert.DoesNotContain("1800", body);
    }

    [Fact]
    public void ShutterPriorityKeepsTheCeiling()
    {
        var body = Convert.ToHexString(LunaImageOptions.SetBody(
            new ImageSettings(Program: ExposureProgram.ShutterPriority, ShutterSeconds: 0.02, IsoCeiling: 3200)));

        Assert.StartsWith(TypesWithCeiling, body);
        Assert.Contains("C001" + Convert.ToHexString(new byte[] { 0x80, 0x19 }), body); // 3200
    }

    [Fact]
    public void AutoPageSendsAnEmptyExposureMessageAndAnExplicitCeilingZero()
    {
        var body = Convert.ToHexString(LunaImageOptions.SetBody(new ImageSettings()));

        Assert.Contains("AA0100", body); // field 21 with no fields = program 0, iso 0, shutter 0
        Assert.Contains("C00100", body); // field 24 = 0, the app's "no ceiling"
    }

    [Theory]
    [InlineData(3, "3806")]    // +0.3 EV, the captured reference point
    [InlineData(-7, "380D")]   // -0.7 EV
    [InlineData(20, "3828")]   // +2 EV
    [InlineData(-20, "3827")]  // -2 EV
    [InlineData(0, "3800")]
    public void ExposureBiasGoesOutAsZigZagSint32(int tenths, string expected)
    {
        var body = Convert.ToHexString(LunaImageOptions.SetBody(new ImageSettings(EvTenths: tenths)));

        Assert.Contains(expected, body);
    }

    [Theory]
    [InlineData(1, "0801")]        // ISO priority
    [InlineData(2, "0802")]        // shutter priority
    [InlineData(3, "0803")]        // manual
    public void ExposureProgramIsAFieldInsideTheNestedMessage(int program, string expected)
    {
        var body = Convert.ToHexString(LunaImageOptions.SetBody(new ImageSettings(Program: (ExposureProgram)program)));

        Assert.Contains(expected, body);
    }

    [Theory]
    [InlineData(100, "1064")]
    [InlineData(160, "10A001")]
    [InlineData(800, "10A006")]
    [InlineData(6400, "108032")]
    public void IsoIsAVarintInsideTheNestedMessage(int iso, string expected)
    {
        var body = Convert.ToHexString(LunaImageOptions.SetBody(new ImageSettings(Iso: iso)));

        Assert.Contains(expected, body);
    }

    [Fact]
    public void ShutterIsAFixed64DoubleInSeconds()
    {
        var body = Convert.ToHexString(LunaImageOptions.SetBody(new ImageSettings(ShutterSeconds: 0.02)));

        Assert.Contains("19" + Double1Over50, body);
    }

    [Fact]
    public void KelvinGoesOutAsAVarint()
    {
        var body = Convert.ToHexString(LunaImageOptions.SetBody(new ImageSettings(Kelvin: 5600)));

        Assert.Contains("B802" + Convert.ToHexString(new byte[] { 0xE0, 0x2B }), body);
    }

    [Fact]
    public void GetBodySendsTheTypeListUnpackedAndNeverAsksForType13()
    {
        var body = Convert.ToHexString(LunaImageOptions.GetBody());

        Assert.StartsWith("0815", body); // field 1 varint, type 21 - unpacked, unlike SET
        Assert.EndsWith("1007", body);   // function mode 7
        Assert.DoesNotContain("080D", body); // type 13 would clear the stored kelvin in the reply
    }

    [Fact]
    public void TypesForLeavesOutTheCeilingWheneverAnIsoIsFixed()
    {
        Assert.Contains(LunaImageOptions.IsoTopLimitType, LunaImageOptions.TypesFor(new ImageSettings()));
        Assert.Contains(LunaImageOptions.IsoTopLimitType,
            LunaImageOptions.TypesFor(new ImageSettings(Program: ExposureProgram.IsoPriority)));
        // A fixed ISO and the ceiling in the same message lose the whole exposure on the device, so the
        // ceiling goes - for every program, not just the one the camera refuses.
        Assert.DoesNotContain(LunaImageOptions.IsoTopLimitType,
            LunaImageOptions.TypesFor(new ImageSettings(Program: ExposureProgram.IsoPriority, Iso: 400)));
        Assert.DoesNotContain(LunaImageOptions.IsoTopLimitType,
            LunaImageOptions.TypesFor(new ImageSettings(Program: ExposureProgram.Auto, Iso: 400)));
    }

    [Fact]
    public void Iq3aIsANameInTheListAndCanBeSwitchedOff()
    {
        var withIq3a = Convert.ToHexString(LunaImageOptions.SetBody(new ImageSettings()));
        var withoutIq3a = Convert.ToHexString(LunaImageOptions.SetBody(new ImageSettings(), withIq3a: false));

        Assert.EndsWith("2364", withIq3a[..26]); // 0A0B + 11 type bytes; ends with 35 (0x23) + IQ 3A 100 (0x64)
        Assert.StartsWith("0A0A", withoutIq3a);
    }

    // --- reading back ------------------------------------------------------------------------------

    /// <summary>
    /// The wrapped reply shape <c>{2: {21: {program 3, iso 800, shutter 0.02}}}</c>, hand-written as the
    /// camera answers a cmd 10.
    /// </summary>
    [Fact]
    public void ParseReadsTheWrappedReply()
    {
        var reply = Convert.FromHexString("1211" + "AA010E" + "080310A00619" + Double1Over50);

        Assert.True(LunaImageOptions.TryParse(reply, out var s));
        Assert.Equal(ExposureProgram.Manual, s.Program);
        Assert.Equal(800, s.Iso);
        Assert.Equal(0.02, s.ShutterSeconds, 6);
    }

    /// <summary>
    /// The camera's automatic exposure outside the video bank comes back as program 5 - measured on the
    /// device in the still/slow-motion bank. It means Auto and must not read as an unknown program:
    /// otherwise the panel would show "Pro" and <see cref="LunaImageOptions.Validate"/> would refuse
    /// every change, including a plain white-balance edit.
    /// </summary>
    [Fact]
    public void ParseFoldsTheStillBanksAutoProgramFiveOntoAuto()
    {
        var reply = Convert.FromHexString("1205AA01020805"); // {2:{21:{1:5}}}

        Assert.True(LunaImageOptions.TryParse(reply, out var s));
        Assert.Equal(ExposureProgram.Auto, s.Program);
        Assert.True(s.IsAuto);
    }

    /// <summary>
    /// A page carrying the still bank's 5 is sendable and goes out exactly like the video bank's Auto
    /// page (empty exposure message), so a read page can be written back unchanged after an edit.
    /// </summary>
    [Fact]
    public void AStillBankAutoPageIsSentLikeTheVideoBankAutoPage()
    {
        var s = new ImageSettings(Program: (ExposureProgram)LunaImageOptions.AutoProgramInStillBank);

        Assert.True(LunaImageOptions.Validate(s, out var problem), problem);
        Assert.Equal(Convert.ToHexString(LunaImageOptions.SetBody(ImageSettings.Auto)),
                     Convert.ToHexString(LunaImageOptions.SetBody(s)));
    }

    /// <summary>The camera stores 4294964096 for "no ISO ceiling" - that must never surface as an ISO.</summary>
    [Fact]
    public void ParseTurnsTheIsoCeilingSentinelIntoZero()
    {
        var reply = Convert.FromHexString("1207" + "C001" + "80E7FFFF0F"); // {2:{24:4294964096}}

        Assert.True(LunaImageOptions.TryParse(reply, out var s));
        Assert.Equal(0, s.IsoCeiling);
    }

    [Fact]
    public void ParseReadsKelvinColourAndTheRestOfThePage()
    {
        // {2:{39:5600, 35:2, 6:1, 93:3, 46:1, 104:3, 7:-7}} - 20 bytes of PhotographyOptions.
        var reply = Convert.FromHexString("1214B802E02B9802023001E80503F00201C00603380D");

        Assert.True(LunaImageOptions.TryParse(reply, out var s));
        Assert.Equal(5600, s.Kelvin);
        Assert.Equal(2, s.ColorMode);
        Assert.Equal(1, s.Sharpness);
        Assert.Equal(3, s.AfMode);
        Assert.Equal(1, s.Metering);
        Assert.Equal(3, s.FilterStrength);
        Assert.Equal(-7, s.EvTenths);
    }

    /// <summary>A zoom reply must not be read as a page full of zeroes.</summary>
    [Fact]
    public void ParseRejectsABodyWithoutAnyOfOurTypes()
    {
        Assert.False(LunaImageOptions.TryParse(Convert.FromHexString("120AA9030000000000000040"), out _));
        Assert.False(LunaImageOptions.TryParse(ReadOnlySpan<byte>.Empty, out _));
    }

    [Fact]
    public void SetAndParseRoundTrip()
    {
        var sent = new ImageSettings(Program: ExposureProgram.ShutterPriority, ShutterSeconds: 0.002,
            IsoCeiling: 6400, EvTenths: -20, Kelvin: 4000, Filter: 24, FilterStrength: 2,
            ColorMode: 2, Sharpness: 0, AfMode: 1, Metering: 1);

        // What the camera would answer: the same nested message, wrapped.
        var inner = LunaImageOptions.SetBody(sent);
        Assert.True(LunaImageOptions.TryParse(inner, out var parsed));

        Assert.Equal(sent.Program, parsed.Program);
        Assert.Equal(sent.Iso, parsed.Iso);
        Assert.Equal(sent.ShutterSeconds, parsed.ShutterSeconds, 6);
        Assert.Equal(sent.IsoCeiling, parsed.IsoCeiling);
        Assert.Equal(sent.EvTenths, parsed.EvTenths);
        Assert.Equal(sent.Kelvin, parsed.Kelvin);
        Assert.Equal(sent.Filter, parsed.Filter);
        Assert.Equal(sent.FilterStrength, parsed.FilterStrength);
        Assert.Equal(sent.ColorMode, parsed.ColorMode);
        Assert.Equal(sent.Sharpness, parsed.Sharpness);
        Assert.Equal(sent.AfMode, parsed.AfMode);
        Assert.Equal(sent.Metering, parsed.Metering);
    }

    // --- value tables and display -------------------------------------------------------------------

    [Fact]
    public void TheThirdStopScaleHoldsTheVerifiedPoints()
    {
        foreach (int verified in new[] { 0, 3, -7, 20, -20 })
            Assert.Contains(verified, LunaImageOptions.EvTenthsSteps);

        Assert.Equal(40, LunaImageOptions.EvTenthsSteps.Max());   // +4 EV
        Assert.Equal(-40, LunaImageOptions.EvTenthsSteps.Min());  // -4 EV
    }

    [Fact]
    public void TheShutterStepsCoverTheVerifiedRange()
    {
        Assert.Equal(1 / 8000.0, LunaImageOptions.ShutterSteps[0], 9);
        Assert.Equal(1 / 5.0, LunaImageOptions.ShutterSteps[^1], 9);
        Assert.All(LunaImageOptions.ShutterSteps, s => Assert.True(s > 0));
    }

    [Theory]
    [InlineData(0.02, "1/50")]
    [InlineData(1 / 8000.0, "1/8000")]
    [InlineData(0.2, "1/5")]
    [InlineData(1.0, "1s")]
    public void ShutterLabelsReadLikeAShutter(double seconds, string expected)
    {
        Assert.Equal(expected, LunaImageOptions.ShutterLabel(seconds));
    }

    [Fact]
    public void ShutterLabelIsNullForAutomatic()
    {
        Assert.Null(LunaImageOptions.ShutterLabel(0));
        Assert.Null(new ImageSettings().ShutterLabel);
    }

    [Fact]
    public void AutoIsTheDefaultAndSaysSo()
    {
        var s = new ImageSettings();

        Assert.True(s.IsAuto);
        Assert.Equal(ExposureProgram.Auto, s.Program);
        Assert.Equal(0, s.Iso);
        Assert.Equal(0, s.ShutterSeconds);
        Assert.Equal("Auto", s.ExposureSummary());
    }

    [Fact]
    public void TheExposureSummaryNamesWhatIsSet()
    {
        var iso = new ImageSettings(Program: ExposureProgram.IsoPriority, Iso: 800, EvTenths: 3);
        Assert.Equal("IsoPriority, ISO 800, EV +0.3", iso.ExposureSummary());

        var shutter = new ImageSettings(Program: ExposureProgram.ShutterPriority, ShutterSeconds: 0.02);
        Assert.Equal("ShutterPriority, 1/50", shutter.ExposureSummary());

        var auto = new ImageSettings(IsoCeiling: 3200);
        Assert.Equal("Auto, ISO max 3200", auto.ExposureSummary());

        // A ceiling next to a fixed ISO never reaches the camera, so it is not named either.
        var isoWithCeiling = new ImageSettings(Program: ExposureProgram.IsoPriority, Iso: 800, IsoCeiling: 3200);
        Assert.Equal("IsoPriority, ISO 800", isoWithCeiling.ExposureSummary());
    }

    // --- what the camera refuses ---------------------------------------------------------------

    /// <summary>
    /// Programm 4 kennt die Kamera wirklich nicht - sie lehnt es ab (gemessen, fw 1.1.15). Programm 3
    /// (Manuell) wurde hier frueher mit abgewiesen, weil sich keine Wirkung zeigen liess; seit der Messung
    /// vom 02.12.2026 ist es erlaubt, weil die Kamera ISO und Verschluss zusammen nur mit Programm 3
    /// speichert (siehe die Tests darunter).
    /// </summary>
    [Theory]
    [InlineData(4)]
    public void ValidateRefusesTheProgramTheCameraDoesNotOffer(int program)
    {
        var s = new ImageSettings(Program: (ExposureProgram)program, Iso: 400);

        Assert.False(LunaImageOptions.Validate(s, out var problem));
        Assert.Contains($"unbekanntes Belichtungsprogramm {program}", problem);
    }

    /// <summary>
    /// Each priority program owns exactly one field: the camera stores the program and quietly leaves the
    /// other program's field alone (measured 1+shutter -&gt; shutter stays auto, 2+ISO -&gt; ISO stays 0).
    /// The answer names every type that was sent, so it is no proof either way - the read-back is.
    /// </summary>
    [Fact]
    public void ValidateRefusesIsoAndShutterTogether()
    {
        Assert.False(LunaImageOptions.Validate(
            new ImageSettings(Program: ExposureProgram.IsoPriority, Iso: 400, ShutterSeconds: 0.02), out var p1));
        Assert.Contains("Verschluss", p1);

        Assert.False(LunaImageOptions.Validate(
            new ImageSettings(Program: ExposureProgram.ShutterPriority, Iso: 400, ShutterSeconds: 0.02), out var p2));
        Assert.Contains("ISO", p2);

        Assert.False(LunaImageOptions.Validate(
            new ImageSettings(ShutterSeconds: 0.02), out var p3));
        Assert.Contains("Verschluss-Prioritaet", p3);
    }

    /// <summary>A priority program without its own field is refused by the camera, so it is refused here.</summary>
    [Fact]
    public void ValidateRefusesAPriorityProgramWithoutItsField()
    {
        Assert.False(LunaImageOptions.Validate(
            new ImageSettings(Program: ExposureProgram.IsoPriority), out var p1));
        Assert.Contains("ohne ISO", p1);

        Assert.False(LunaImageOptions.Validate(
            new ImageSettings(Program: ExposureProgram.ShutterPriority), out var p2));
        Assert.Contains("ohne Verschluss", p2);
    }

    /// <summary>The two shapes the GUI actually sends have to pass.</summary>
    [Fact]
    public void ValidateAcceptsTheTwoProPagesAndAuto()
    {
        Assert.True(LunaImageOptions.Validate(
            new ImageSettings(Program: ExposureProgram.IsoPriority, Iso: 400), out var p1), p1);
        Assert.True(LunaImageOptions.Validate(
            new ImageSettings(Program: ExposureProgram.ShutterPriority, ShutterSeconds: 0.02), out var p2), p2);
        Assert.True(LunaImageOptions.Validate(ImageSettings.Auto, out var p3), p3);
    }

    /// <summary>
    /// Manuell (Programm 3) ist seit der Messung vom 02.12.2026 erlaubt: die Kamera speichert ISO und
    /// Verschluss zusammen nur dann (ISO-Prio mit Verschluss faellt dagegen weg). Ob die Belichtung
    /// sichtbar wirkt, beurteilt der Bediener am Bild - gemessen ist nur, dass sie gespeichert wird.
    /// </summary>
    [Fact]
    public void ValidateAcceptsManualWithBothLevers()
    {
        var page = new ImageSettings(Program: ExposureProgram.Manual, Iso: 400, ShutterSeconds: 1 / 60.0);
        Assert.True(LunaImageOptions.Validate(page, out var p), p);
        Assert.Equal(new[] { 0, 1, 2, 3 }, LunaImageOptions.Programs.Select(x => x.Value).ToArray());
    }

    /// <summary>Ein Manuell-SET traegt Programm, ISO und Verschluss - und laesst die Obergrenze weg,
    /// sonst wirft die Kamera die ganze Belichtung weg (gemessen 02.12.2026).</summary>
    [Fact]
    public void AManualPageCarriesBothLeversAndLeavesTheCeilingOut()
    {
        var body = LunaImageOptions.SetBody(new ImageSettings(
            Program: ExposureProgram.Manual, Iso: 800, ShutterSeconds: 1 / 60.0, IsoCeiling: 3200));

        Assert.True(LunaImageOptions.TryParse(body, out var back));
        Assert.Equal(ExposureProgram.Manual, back.Program);
        Assert.Equal(800, back.Iso);
        Assert.Equal(1 / 60.0, back.ShutterSeconds);
        Assert.Equal(0, back.IsoCeiling);
    }

    /// <summary>
    /// Das Protokoll nennt die Optionen, die im Body stehen - nicht mehr. Ein 8334-Body ist oft ein
    /// Fragment, und ein Fragment als ganze Seite auszugeben hat im Log "Kamera meldet Auto" behauptet,
    /// obwohl die Kamera auf ISO-Vorrang stand (gemessen 02.12.2026).
    /// </summary>
    [Fact]
    public void DescribeTypesNamesWhatIsReallyInTheBody()
    {
        // Ganze Seite mit ISO-Vorrang und ISO: Typ 24 faellt weg (Iso > 0), 21 und 7 bleiben.
        var full = LunaImageOptions.SetBody(new ImageSettings(
            Program: ExposureProgram.IsoPriority, Iso: 400, IsoCeiling: 3200, EvTenths: 7));
        string text = LunaImageOptions.DescribeTypes(full);
        Assert.Contains("21 Belichtung", text);
        Assert.Contains("7 EV", text);
        Assert.DoesNotContain("24", text);

        // Fragment, wie es die Kamera bei einer Filteraenderung schickt: nur Option 18.
        string fragment = LunaImageOptions.DescribeTypes(new byte[] { 0x08, 0x12, 0x12, 0x02, 0x90, 0x01 });
        Assert.Equal("18 Filter", fragment);

        // Leerer Body: ehrlich nichts.
        Assert.Equal("keine Option genannt", LunaImageOptions.DescribeTypes(ReadOnlySpan<byte>.Empty));
    }
}
