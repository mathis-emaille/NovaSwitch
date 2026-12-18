using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>User settings, stored in %LOCALAPPDATA%\NovaSwitch\settings.json.</summary>
record Config(Mode Mode = Mode.Auto,
              IReadOnlyDictionary<string, string>? A = null, IReadOnlyDictionary<string, string>? B = null,
              bool Telemetry = true, Guid InstallId = default,
              bool StartupDefaulted = false, string Device = "", string Language = "",
              // Settings of 1.1 and earlier, read once and folded into the profiles.
              string? On = null, string? Off = null, bool? Enabled = null)
{
    static readonly string Folder = Path.Combine(Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData), "NovaSwitch");
    static readonly string FileName = Path.Combine(Folder, "settings.json");
    static readonly JsonSerializerOptions Json = new() {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };
    static readonly IReadOnlyDictionary<string, string> Empty = new Dictionary<string, string>();

    public IReadOnlyDictionary<string, string> this[Slot slot] => (slot == Slot.A ? A : B) ?? Empty;

    public Config With(Slot slot, IReadOnlyDictionary<string, string> profile) =>
        slot == Slot.A ? this with { A = profile } : this with { B = profile };

    public static Config Load()
    {
        var config = File.Exists(FileName) ? JsonSerializer.Deserialize<Config>(File.ReadAllText(FileName), Json)! : new();
        return config.Migrate();
    }

    /// <summary>First run, or settings of 1.1: the headset output when connected, the speakers when not.</summary>
    Config Migrate() => A != null && B != null ? this : this with {
        Mode = Enabled == false ? Mode.Pause : Mode,
        A = A ?? new Dictionary<string, string> { [Profile.Output] = string.IsNullOrEmpty(On) ? Profile.Headset : On },
        B = B ?? new Dictionary<string, string> { [Profile.Output] = string.IsNullOrEmpty(Off) ? Profile.Speakers : Off },
        On = null, Off = null, Enabled = null
    };

    public void Save()
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(FileName + ".tmp", JsonSerializer.Serialize(this, Json));
        File.Move(FileName + ".tmp", FileName, true);
    }
}
