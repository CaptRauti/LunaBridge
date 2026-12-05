using System.Text;

namespace LunaBridge.Core.Networking;

/// <summary>
/// Builds the Windows WLAN profile XML for the camera AP.
///
/// Why we generate it at all: Windows only joins a network it has a saved profile for, and the
/// camera's AP password is read over BLE during pairing — it exists on no other machine. Without
/// this file the user has to type SSID and password by hand into the Windows WLAN list, which is
/// exactly the step this project exists to remove.
///
/// The two settings that carry the meaning:
/// <list type="bullet">
/// <item><c>connectionMode = auto</c>: the camera is the only network on this adapter, so Windows
/// may join it as soon as it appears. Joining is what we want; the adapter is dedicated.</item>
/// <item><c>autoSwitch = false</c>: while associated with the camera, Windows must <em>not</em> go
/// looking for another network. That is the "hotspot protection" on the camera side — a background
/// scan away from the AP costs frames, and on a weak link it costs the session.</item>
/// </list>
///
/// The <b>real</b> protection for the internet connection is not in this file: the profile is
/// imported for one adapter only (<see cref="WlanAdapterSetup"/>), so the internet adapter never
/// holds a profile for the camera SSID and can never be tempted to join it. Two independent
/// mechanisms, and the second one is verified after import.
/// </summary>
public static class WlanProfileXml
{
    /// <summary>A passphrase has to be 8..63 characters; 64 hex characters are a raw key instead.</summary>
    public const int MinPassphraseLength = 8;
    public const int MaxPassphraseLength = 63;
    public const int MaxSsidBytes = 32;

    public sealed record ValidationResult(bool Ok, string? Problem = null)
    {
        public static readonly ValidationResult Valid = new(true);
        public static ValidationResult Invalid(string problem) => new(false, problem);
    }

    /// <summary>
    /// Check SSID and password before anything touches netsh. A malformed profile is imported by
    /// netsh without complaint and only fails at join time, where the error ("no profile" or a
    /// silent 20 s timeout) points at the wrong place — so the check belongs here.
    /// </summary>
    public static ValidationResult Validate(string? ssid, string? password)
    {
        if (string.IsNullOrWhiteSpace(ssid))
            return ValidationResult.Invalid("the SSID is empty");

        // The SSID is an 802.11 field of 32 *bytes*, not 32 characters. An ASCII camera SSID is
        // 1 byte per char, but counting characters would let a 32-char UTF-8 SSID through with 40+
        // bytes and produce a profile Windows refuses.
        if (Encoding.UTF8.GetByteCount(ssid) > MaxSsidBytes)
            return ValidationResult.Invalid($"the SSID is longer than {MaxSsidBytes} bytes");

        if (string.IsNullOrEmpty(password))
            return ValidationResult.Invalid("the password is empty");

        if (IsHexKey(password)) return ValidationResult.Valid;

        if (password.Length < MinPassphraseLength)
            return ValidationResult.Invalid(
                $"the password is shorter than {MinPassphraseLength} characters and not a 64-digit key");

        if (password.Length > MaxPassphraseLength)
            return ValidationResult.Invalid(
                $"the password is longer than {MaxPassphraseLength} characters and not a 64-digit key");

        return ValidationResult.Valid;
    }

    /// <summary>Exactly 64 hex digits means a raw key, not a passphrase — Windows wants a different keyType for it.</summary>
    public static bool IsHexKey(string password) =>
        password.Length == 64 && password.All(Uri.IsHexDigit);

    /// <summary>
    /// The profile XML for <paramref name="ssid"/>. Throws <see cref="ArgumentException"/> when
    /// <see cref="Validate"/> says no, so a bad profile cannot reach netsh by accident.
    /// </summary>
    public static string Build(string ssid, string password)
    {
        var check = Validate(ssid, password);
        if (!check.Ok) throw new ArgumentException($"invalid WLAN profile: {check.Problem}", nameof(ssid));

        string name = Escape(ssid);
        string key = Escape(password);
        string keyType = IsHexKey(password) ? "networkKey" : "passPhrase";

        var sb = new StringBuilder();
        sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n");
        sb.Append("<WLANProfile xmlns=\"http://www.microsoft.com/networking/WLAN/profile/v1\">\n");
        sb.Append("  <name>").Append(name).Append("</name>\n");
        sb.Append("  <SSIDConfig>\n");
        sb.Append("    <SSID>\n");
        sb.Append("      <name>").Append(name).Append("</name>\n");
        sb.Append("    </SSID>\n");
        sb.Append("    <nonBroadcast>false</nonBroadcast>\n");
        sb.Append("  </SSIDConfig>\n");
        sb.Append("  <connectionType>ESS</connectionType>\n");
        // Join as soon as the camera is up: this adapter has no other job.
        sb.Append("  <connectionMode>auto</connectionMode>\n");
        // ... but never leave it again for another network - that is the frame drop nobody sees.
        sb.Append("  <autoSwitch>false</autoSwitch>\n");
        sb.Append("  <MSM>\n");
        sb.Append("    <security>\n");
        sb.Append("      <authEncryption>\n");
        sb.Append("        <authentication>WPA2PSK</authentication>\n");
        sb.Append("        <encryption>AES</encryption>\n");
        sb.Append("        <useOneX>false</useOneX>\n");
        sb.Append("      </authEncryption>\n");
        sb.Append("      <sharedKey>\n");
        sb.Append("        <keyType>").Append(keyType).Append("</keyType>\n");
        // protected=false: the key is passed as plain text inside the profile, which is what netsh
        // expects for a generated file. Windows stores it encrypted in its own profile store
        // afterwards; the temporary file we hand to netsh is deleted right after the import.
        sb.Append("        <protected>false</protected>\n");
        sb.Append("        <keyMaterial>").Append(key).Append("</keyMaterial>\n");
        sb.Append("      </sharedKey>\n");
        sb.Append("    </security>\n");
        sb.Append("  </MSM>\n");
        sb.Append("</WLANProfile>\n");
        return sb.ToString();
    }

    /// <summary>
    /// XML-escape a value for a text node. A password containing <c>&amp;</c>, <c>&lt;</c> or a
    /// quote is legal on the camera and would otherwise produce an XML file netsh rejects with a
    /// parse error that names no field.
    /// </summary>
    public static string Escape(string value)
    {
        var sb = new StringBuilder(value.Length + 8);
        foreach (char c in value)
        {
            switch (c)
            {
                case '&': sb.Append("&amp;"); break;
                case '<': sb.Append("&lt;"); break;
                case '>': sb.Append("&gt;"); break;
                case '"': sb.Append("&quot;"); break;
                case '\'': sb.Append("&apos;"); break;
                default: sb.Append(c); break;
            }
        }
        return sb.ToString();
    }
}
