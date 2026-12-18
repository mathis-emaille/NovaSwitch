using System.Globalization;

/// <summary>What NovaSwitch does: follow the headset, hold one profile, or change nothing.</summary>
enum Mode { Auto, A, B, Pause }

/// <summary>The two profiles: A is applied when the headset is connected, B when it is not.</summary>
enum Slot { A, B }

/// <summary>
/// A profile is the Sonar state wanted for one headset state, stored as a flat dictionary: each key
/// is one setting, and a missing key means "leave it unchanged". Values are device ids, Sonar preset
/// ids, volumes (0 to 1) or mute flags ("1" or "0"). Profiles are never changed in place: an edit
/// makes a new dictionary, so <see cref="Config"/> equality still tells when the settings changed.
/// </summary>
static class Profile
{
    public const string Output = "output", Mic = "mic";

    /// <summary>Device values resolved at switch time, so they follow the detected headset.</summary>
    public const string Headset = "@headset", Speakers = "@speakers";

    /// <summary>Sonar channels, in the order Sonar shows them. chatCapture is the microphone.</summary>
    public static readonly string[] Channels = { "game", "chatRender", "media", "aux", "chatCapture" };

    /// <summary>Volume rows: the master, then every channel.</summary>
    public static readonly string[] Levels = ["master", .. Channels];

    /// <summary>Sonar Streamer mixes: what you hear, and what the stream gets.</summary>
    public const string Monitoring = "monitoring", Streaming = "streaming";
    public static readonly string[] Mixes = { Monitoring, Streaming };

    public static string Eq(string channel) => "eq." + channel;
    public static string Volume(string mix, string level) => $"vol.{mix}.{level}";
    public static string Mute(string mix, string level) => $"mute.{mix}.{level}";

    public static bool IsLevel(string key) =>
        key.StartsWith("vol.", StringComparison.Ordinal) || key.StartsWith("mute.", StringComparison.Ordinal);

    public static string Format(double volume) =>
        Math.Round(Math.Clamp(volume, 0, 1), 2).ToString(CultureInfo.InvariantCulture);

    public static double? ParseVolume(string? value) =>
        double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? Math.Clamp(v, 0, 1) : null;

    public static string Flag(bool on) => on ? "1" : "0";

    /// <summary>A copy of the profile with the changes applied; a null value removes the setting.</summary>
    public static IReadOnlyDictionary<string, string> With(this IReadOnlyDictionary<string, string> profile,
        params (string Key, string? Value)[] changes)
    {
        var copy = new Dictionary<string, string>(profile);
        foreach (var (key, value) in changes)
            if (value == null) copy.Remove(key);
            else copy[key] = value;
        return copy;
    }
}
