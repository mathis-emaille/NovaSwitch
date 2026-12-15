using System.Text.Json;

record Config(string On = "",
              string Off = "",
              bool Enabled = true, bool Telemetry = true, Guid InstallId = default,
              bool StartupDefaulted = false, string Device = "", string Language = "")
{
    static readonly string Folder = Path.Combine(Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData), "NovaSwitch");
    static readonly string FileName = Path.Combine(Folder, "settings.json");
    public static Config Load() => File.Exists(FileName)
        ? JsonSerializer.Deserialize<Config>(File.ReadAllText(FileName))! : new();
    public void Save()
    {
        Directory.CreateDirectory(Folder);
        File.WriteAllText(FileName + ".tmp", JsonSerializer.Serialize(this));
        File.Move(FileName + ".tmp", FileName, true);
    }
}
