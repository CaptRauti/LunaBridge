using System.Globalization;
using System.Text.Json.Serialization;

namespace LunaBridge.Core.Presets;

/// <summary>
/// One PTZ preset: where the head looks, how far it is zoomed and which lens is fitted.
/// </summary>
/// <remarks>
/// The angles are the operator's own numbers — the same ones the gimbal sliders show — not the
/// values that go on the wire. On a rotated or mirrored picture the client flips them on the way
/// out (<see cref="Video.ImageTransform.ApplyOperatorAxes"/>); a preset saved as "look left" has to
/// keep meaning "look left" when the operator later switches the geometry.
/// </remarks>
/// <param name="Name">What the operator called it; may be empty, the UI then falls back to the slot number.</param>
/// <param name="Yaw">Pan in degrees, the slider's own value.</param>
/// <param name="Pitch">Tilt in degrees, the slider's own value.</param>
/// <param name="Zoom">Zoom stage the camera reported (1x-15x wide, 4.5x-22.5x tele); null = leave the zoom alone.</param>
/// <param name="Lens">Lens this preset was saved with ("wide"/"tele"); null = leave it alone.</param>
public sealed record PtzPreset(string Name, double Yaw, double Pitch, double? Zoom = null, string? Lens = null)
{
    /// <summary>Name for the UI: the operator's, or empty (the caller knows the slot number).</summary>
    [JsonIgnore]
    public string DisplayName => string.IsNullOrWhiteSpace(Name) ? string.Empty : Name.Trim();

    /// <summary>
    /// One line for the log and the HTTP status, e.g. <c>Halle yaw=12.5 pitch=-3 zoom=6x tele</c>.
    /// Invariant culture on purpose: this text is read back by machines (the control endpoint), and
    /// a German decimal comma in a machine-read field is a bug waiting to happen.
    /// </summary>
    public string Describe()
    {
        var text = string.Format(CultureInfo.InvariantCulture, "{0} yaw={1:0.#} pitch={2:0.#}",
                                 DisplayName.Length > 0 ? DisplayName : "Preset", Yaw, Pitch);
        if (Zoom is { } zoom) text += string.Format(CultureInfo.InvariantCulture, " zoom={0:0.#}x", zoom);
        if (!string.IsNullOrWhiteSpace(Lens)) text += " " + Lens.Trim();
        return text;
    }

    /// <summary>True when this preset also carries a zoom stage to recall.</summary>
    [JsonIgnore]
    public bool HasZoom => Zoom is not null;
}

/// <summary>
/// The six preset slots of one camera.
/// </summary>
/// <remarks>
/// Slots are numbered 1..6 — that is the numbering the operator sees, the numbering on the hotkeys
/// (Ctrl+1) and the numbering in the HTTP API (/api/preset/3). Internally they are a list, so the
/// JSON in settings.json is a plain array where index 0 is slot 1 and a null entry is an empty slot.
/// A camera that never used presets therefore costs six nulls and nothing else.
/// </remarks>
public sealed class PtzPresetSet
{
    /// <summary>Number of slots per camera — the fixed row of buttons in the UI.</summary>
    public const int SlotCount = 6;

    /// <summary>
    /// The slots in order; index 0 is slot 1. Public because this is the shape that lands in
    /// settings.json — the indexer below is the way to read and write it.
    /// </summary>
    public List<PtzPreset?> Slots { get; set; } = NewSlots();

    /// <summary>An empty set of six slots.</summary>
    public static PtzPresetSet Empty => new();

    private static List<PtzPreset?> NewSlots()
    {
        var slots = new List<PtzPreset?>(SlotCount);
        for (var i = 0; i < SlotCount; i++) slots.Add(null);
        return slots;
    }

    /// <summary>
    /// Brings the list back to exactly <see cref="SlotCount"/> entries. Needed after loading
    /// settings.json: a hand-edited file may hold four entries, and the UI would then draw four
    /// buttons while the API answers "no such slot" for 5 and 6.
    /// </summary>
    public void Normalize()
    {
        Slots ??= NewSlots();
        while (Slots.Count < SlotCount) Slots.Add(null);
        while (Slots.Count > SlotCount) Slots.RemoveAt(Slots.Count - 1);
    }

    /// <summary>The preset in a slot (1..6), or null when the slot is empty.</summary>
    public PtzPreset? this[int slot]
    {
        get { return Get(slot); }
        set { Set(slot, value); }
    }

    public PtzPreset? Get(int slot)
    {
        ValidateSlot(slot);
        Normalize();
        return Slots[slot - 1];
    }

    /// <summary>Writes a slot. <paramref name="preset"/> null clears it.</summary>
    public void Set(int slot, PtzPreset? preset)
    {
        ValidateSlot(slot);
        Normalize();
        Slots[slot - 1] = preset;
    }

    /// <summary>The filled slots as (slot, preset) pairs, in order — what the UI draws and the API lists.</summary>
    public IEnumerable<(int Slot, PtzPreset Preset)> Filled()
    {
        Normalize();
        for (var i = 0; i < SlotCount; i++)
            if (Slots[i] is { } preset) yield return (i + 1, preset);
    }

    /// <summary>How many slots are in use — for the status line and for "there is nothing to recall".</summary>
    /// <remarks>Not part of the file: the count follows from the slots, and a stored copy could disagree with them.</remarks>
    [JsonIgnore]
    public int Count => Filled().Count();

    /// <summary>True when no slot is in use — the settings file then stores no preset block at all.</summary>
    [JsonIgnore]
    public bool IsEmpty => Count == 0;

    /// <summary>One line listing the filled slots, e.g. <c>1 Eingang, 3 Kanzel</c>, or empty when none.</summary>
    public string Describe()
        => string.Join(", ", Filled().Select(f => $"{f.Slot} {f.Preset.DisplayName}".TrimEnd()));

    /// <summary>First filled slot whose name matches (case-insensitive), or 0 — used by the API's name form.</summary>
    public int FindByName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return 0;
        var wanted = name.Trim();
        foreach (var (slot, preset) in Filled())
            if (string.Equals(preset.DisplayName, wanted, StringComparison.OrdinalIgnoreCase)) return slot;
        return 0;
    }

    /// <summary>
    /// Reads a slot number from text. Strict on purpose: only "1".."6" (no sign, no decimal point,
    /// no leading zeros beyond the single digit) — the value arrives from a URL segment or a
    /// command line, and "3x" or "03" quietly meaning slot 3 is how a typo turns into a moving head.
    /// </summary>
    public static bool TryParseSlot(string? text, out int slot)
    {
        slot = 0;
        if (text is not { Length: 1 }) return false;
        var ch = text[0];
        if (ch < '1' || ch > '9') return false;
        var value = ch - '0';
        if (value > SlotCount) return false;
        slot = value;
        return true;
    }

    private static void ValidateSlot(int slot)
    {
        if (slot < 1 || slot > SlotCount)
            throw new ArgumentOutOfRangeException(nameof(slot), slot, $"slot must be 1..{SlotCount}");
    }
}
