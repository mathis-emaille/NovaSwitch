static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        switch (args) {
            case ["--check", var path]:
                try { Check(path).GetAwaiter().GetResult(); }
                catch (Exception e) { File.AppendAllText(path, e.ToString()); }
                return;
            case ["--preview", var path, .. var rest]:
                ApplicationConfiguration.Initialize();
                Preview.Panel(path, rest.FirstOrDefault());
                return;
            case ["--window-preview", var path, .. var rest]:
                ApplicationConfiguration.Initialize();
                Preview.Window(path, rest.FirstOrDefault(a => a != "live"), rest.Contains("live"));
                return;
        }
        using var mutex = new Mutex(true, @"Local\NovaSwitch", out bool first);
        if (!first) return;
        ApplicationConfiguration.Initialize();
        try { using var tray = new Tray(); Application.Run(tray); }
        catch (Exception e) { MessageBox.Show(e.Message, "NovaSwitch"); }
    }

    public static Icon AppIcon()
    {
        using var stream = typeof(Program).Assembly.GetManifestResourceStream("Nova.ico");
        return stream != null ? new Icon(stream) : Icon.ExtractAssociatedIcon(Application.ExecutablePath)!;
    }

    /// <summary>Diagnostics for issues: what GG and Sonar report, written to a text file.</summary>
    static async Task Check(string path)
    {
        var sonar = new Sonar();
        await sonar.Discover();
        // Written first, so the file is useful even when the headset is not supported.
        File.WriteAllText(path, "Wireless devices: " + await sonar.WirelessDevices() + "\n");
        var outputs = await sonar.Outputs();
        var mics = await sonar.Mics();
        File.AppendAllText(path,
            $"Detected={sonar.Active} ({Sonar.Pretty(sonar.Active)}), connected={await sonar.Connected()}, " +
            $"monitor={await sonar.Current()}, mic={await sonar.Current(Sonar.Mic)}\n" +
            "Outputs:\n" + string.Join("\n", outputs.Select(d => $"{d.Name}: {d.Id}")) +
            "\nMicrophones:\n" + string.Join("\n", mics.Select(d => $"{d.Name}: {d.Id}")));
    }
}
