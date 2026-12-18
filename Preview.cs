using System.Globalization;

/// <summary>Sample data for the README pictures: no device or preset of the person running it.</summary>
sealed record Demo(Config Config, AudioDevice[] Outputs, AudioDevice[] Mics, Preset[] Presets,
                   Dictionary<string, string> Levels, string Headset)
{
    public static Demo Create()
    {
        AudioDevice[] outputs = { new("headphones", "Headphones (Arctis Nova Pro Wireless)"), new("speakers", "Speakers (Realtek Audio)") };
        AudioDevice[] mics = { new("headset-mic", "Microphone (Arctis Nova Pro Wireless)"), new("usb-mic", "USB Microphone") };
        Preset[] presets = {
            new("game", "Footsteps", "game", true, true), new("chat", "Clarity", "chatRender", false, false),
            new("media", "Music: Deep Bass", "media", false, false), new("mic", "Broadcast", "chatCapture", false, false),
            new("flat", "Flat", "game", false, false)
        };
        var levels = Profile.Mixes.SelectMany(mix => Profile.Levels.SelectMany(level => new[] {
            KeyValuePair.Create(Profile.Volume(mix, level), "1"), KeyValuePair.Create(Profile.Mute(mix, level), "0") }))
            .ToDictionary();
        var a = new Dictionary<string, string> {
            [Profile.Output] = Profile.Headset, [Profile.Mic] = Profile.Headset,
            [Profile.Eq("game")] = "game", [Profile.Eq("chatRender")] = "chat",
            [Profile.Eq("media")] = "media", [Profile.Eq("chatCapture")] = "mic",
            [Profile.Volume(Profile.Monitoring, "master")] = "1", [Profile.Mute(Profile.Monitoring, "master")] = "0",
            [Profile.Volume(Profile.Monitoring, "game")] = "0.8", [Profile.Mute(Profile.Monitoring, "game")] = "0",
            [Profile.Volume(Profile.Monitoring, "chatRender")] = "0.65", [Profile.Mute(Profile.Monitoring, "chatRender")] = "0",
            [Profile.Volume(Profile.Monitoring, "media")] = "0.4", [Profile.Mute(Profile.Monitoring, "media")] = "1"
        };
        var b = new Dictionary<string, string> { [Profile.Output] = Profile.Speakers, [Profile.Mic] = "usb-mic" };
        return new(new Config(A: a, B: b), outputs, mics, presets, levels, "Arctis Nova Pro Wireless");
    }
}

/// <summary>Command-line renderings of the panel and the window, for the README and visual checks.</summary>
static class Preview
{
    const float Scale = 2;

    /// <summary>--preview path [language]: the tray panel with sample content.</summary>
    public static void Panel(string path, string? language)
    {
        Use(language);
        using var icon = Program.AppIcon();
        using var bitmap = Flyout.Preview(icon);
        bitmap.Save(path);
    }

    /// <summary>
    /// --window-preview path [language] [live]: the window with sample data, framed and cut to the
    /// height of a real window. With live, the full window from the GG and Sonar state of this PC, read
    /// only: nothing is switched or saved, and profile A shows the current Sonar state.
    /// </summary>
    public static void Window(string path, string? language, bool live)
    {
        using var switcher = new Switcher(Config.Load(), readOnly: true);
        Use(language ?? switcher.Config.Language);
        using var icon = Program.AppIcon();
        using var window = new Window(switcher, icon);
        window.Shown += async (_, _) => {
            try {
                if (live) await switcher.LoadReadOnly(capture: true);
                else switcher.LoadDemo(Demo.Create());
                await Task.Delay(live ? 1500 : 100); // presets and volumes load with the window
                using var content = window.Render(Scale, live ? null : 1046);
                using var bitmap = live ? new Bitmap(content) : Ui.Framed(content, Scale);
                bitmap.Save(path);
            }
            catch (Exception e) { File.WriteAllText(path + ".txt", e.ToString()); }
            window.Close();
        };
        Application.Run(window);
    }

    static void Use(string? language)
    {
        if (string.IsNullOrEmpty(language)) return;
        L10n.Use(new CultureInfo(language));
    }
}
