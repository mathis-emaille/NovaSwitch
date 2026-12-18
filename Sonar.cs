using System.Text.Json;

/// <summary>A physical Windows audio endpoint, output or microphone.</summary>
record AudioDevice(string Id, string Name);

/// <summary>A Sonar preset (a "config"): equalizer and effects for one channel.</summary>
record Preset(string Id, string Name, string Channel, bool Custom, bool Favorite);

/// <summary>
/// Client for the local GG and Sonar web APIs. They are internal and undocumented: every route used
/// here is listed in docs/how-it-works.md, and --check reads them all.
/// </summary>
sealed class Sonar
{
    static readonly string Props = Path.Combine(Environment.GetFolderPath(
        Environment.SpecialFolder.CommonApplicationData), @"SteelSeries\GG\coreProps.json");
    // GG uses a local self-signed certificate. Only allow literal loopback endpoints.
    readonly HttpClient http = new(new HttpClientHandler {
        UseProxy = false, AllowAutoRedirect = false,
        ServerCertificateCustomValidationCallback = (request, _, _, _) =>
            request.RequestUri?.Host == "127.0.0.1"
    }) { Timeout = TimeSpan.FromSeconds(3) };
    string engine = "", sonar = "";

    static string Local(string url, string scheme)
    {
        var uri = new Uri(url);
        if (uri.Host != "127.0.0.1" || uri.Scheme != scheme || uri.UserInfo.Length != 0)
            throw new InvalidDataException(L10n.Current.UnexpectedGGAddress);
        return uri.GetLeftPart(UriPartial.Authority);
    }

    async Task<JsonElement> Get(string url) =>
        JsonSerializer.Deserialize<JsonElement>(await http.GetByteArrayAsync(url));

    public async Task Discover()
    {
        var props = JsonSerializer.Deserialize<JsonElement>(await File.ReadAllBytesAsync(Props));
        engine = Local("https://" + props.GetProperty("encryptedAddress").GetString(), "https");
        var gg = Local("https://" + props.GetProperty("ggEncryptedAddress").GetString(), "https");
        var apps = await Get(gg + "/subApps");
        sonar = Local(apps.GetProperty("subApps").GetProperty("sonar").GetProperty("metadata")
            .GetProperty("webServerAddress").GetString()!, "http");
    }

    /// <summary>Raw wireless device list from GG, for --check on headsets NovaSwitch does not know yet.</summary>
    public async Task<string> WirelessDevices() =>
        (await Get(engine + "/v1/wirelessDeviceConnectionStatus")).ToString();

    /// <summary>Headset to follow, as a GG device name. Empty: pick one automatically.</summary>
    public string Device { get; set; } = "";
    /// <summary>Headset followed at the last read.</summary>
    public string Active { get; private set; } = "";
    /// <summary>Every wireless headset GG reported at the last read.</summary>
    public IReadOnlyList<string> Found { get; private set; } = Array.Empty<string>();

    static string NameOf(JsonElement d) => d.GetProperty("deviceName").GetString() ?? "";

    /// <summary>
    /// Auto-detection. GG lists every wireless transmitter it manages, base station or USB dongle,
    /// with the link state to its headset. Keep the chosen one; otherwise prefer the Nova Pro base
    /// station (tested), then a connected headset, then the first one.
    /// </summary>
    async Task<JsonElement> Wireless()
    {
        var devices = (await Get(engine + "/v1/wirelessDeviceConnectionStatus")).GetProperty("devices")
            .EnumerateArray()
            .Where(d => d.TryGetProperty("deviceName", out _) &&
                d.TryGetProperty("isConnected", out var c) && c.ValueKind is JsonValueKind.True or JsonValueKind.False)
            .ToList();
        Found = devices.Select(NameOf).ToList();
        if (devices.Count == 0) throw new InvalidDataException(L10n.Current.NoHeadset);
        var pick = devices.FirstOrDefault(d => NameOf(d) == Device);
        if (pick.ValueKind == JsonValueKind.Undefined)
            pick = devices.FirstOrDefault(d => NameOf(d).StartsWith("arctis_nova_pro", StringComparison.Ordinal));
        if (pick.ValueKind == JsonValueKind.Undefined)
            pick = devices.FirstOrDefault(d => d.GetProperty("isConnected").GetBoolean());
        if (pick.ValueKind == JsonValueKind.Undefined) pick = devices[0];
        Active = NameOf(pick);
        return pick;
    }

    /// <summary>"arctis_nova_pro_wireless_xbox_tx" becomes "Arctis Nova Pro Wireless Xbox".</summary>
    public static string Pretty(string device)
    {
        var words = device.Split('_', StringSplitOptions.RemoveEmptyEntries).ToList();
        if (words.Count > 1 && words[^1] is "tx" or "dongle") words.RemoveAt(words.Count - 1);
        return string.Join(' ', words.Select(w => w.Length <= 2 && w.Any(char.IsDigit) ? w.ToUpperInvariant()
            : char.ToUpperInvariant(w[0]) + w[1..]));
    }

    public async Task<bool> Connected() => (await Wireless()).GetProperty("isConnected").GetBoolean();

    /// <summary>Headset endpoint GG reports for the followed headset: "{0.0.0." is a render device, "{0.0.1." a capture one.</summary>
    async Task<string?> HeadsetEndpoint(string prefix) => (await Wireless()).GetProperty("mmDevices")
        .EnumerateArray().Select(id => id.GetString())
        .FirstOrDefault(id => id?.StartsWith(prefix, StringComparison.Ordinal) == true);

    public Task<string?> HeadsetOutput() => HeadsetEndpoint("{0.0.0.");
    public Task<string?> HeadsetMic() => HeadsetEndpoint("{0.0.1.");

    /// <summary>Physical devices of one direction: "render" for outputs, "capture" for microphones.</summary>
    async Task<AudioDevice[]> Devices(string flow) =>
        (await Get(sonar + "/audioDevices")).EnumerateArray()
        .Where(d => d.GetProperty("dataFlow").GetString() == flow &&
            d.GetProperty("state").GetString() == "active" && !d.GetProperty("isVad").GetBoolean())
        .Select(d => new AudioDevice(d.GetProperty("id").GetString()!, d.GetProperty("friendlyName").GetString()!))
        .OrderBy(d => d.Name).ToArray();

    public Task<AudioDevice[]> Outputs() => Devices("render");
    public Task<AudioDevice[]> Mics() => Devices("capture");

    /// <summary>The built-in speakers, by their Windows name in English or French.</summary>
    public static string? DefaultSpeakers(IEnumerable<AudioDevice> outputs) => outputs.FirstOrDefault(d =>
        d.Name.StartsWith("Speakers (", StringComparison.OrdinalIgnoreCase) ||
        d.Name.StartsWith("Haut-parleurs (", StringComparison.OrdinalIgnoreCase))?.Id;

    /// <summary>Sonar stream redirections: "monitoring" is what you hear, "mic" is the microphone Sonar captures.</summary>
    public const string Monitoring = "monitoring", Mic = "mic";

    public async Task<string> Current(string redirection = Monitoring)
    {
        if ((await Get(sonar + "/v1/status")).GetProperty("mode").GetString() != "stream")
            throw new InvalidDataException(L10n.Current.StreamerRequired);
        return (await Get(sonar + "/streamRedirections")).EnumerateArray()
            .Single(d => d.GetProperty("streamRedirectionId").GetString() == redirection)
            .GetProperty("deviceId").GetString()!;
    }

    public async Task Select(string id, string redirection = Monitoring)
    {
        using var response = await http.PutAsync(sonar + "/streamRedirections/" + redirection + "/deviceId/" +
            Uri.EscapeDataString(id), null);
        response.EnsureSuccessStatusCode();
        if (await Current(redirection) != id) throw new InvalidDataException(L10n.Current.SwitchNotConfirmed);
    }

    async Task Put(string path)
    {
        using var response = await http.PutAsync(sonar + path, null);
        response.EnsureSuccessStatusCode();
    }

    /// <summary>Every preset, without its equalizer data. The list is large (hundreds of game
    /// presets): read it as a stream and keep only the names.</summary>
    public async Task<Preset[]> Presets()
    {
        await using var stream = await http.GetStreamAsync(sonar + "/configs");
        using var doc = await JsonDocument.ParseAsync(stream);
        return doc.RootElement.EnumerateArray().Select(c => new Preset(
                c.GetProperty("id").GetString()!, c.GetProperty("name").GetString() ?? "",
                c.GetProperty("virtualAudioDevice").GetString() ?? "",
                !c.GetProperty("isPreset").GetBoolean(),
                c.TryGetProperty("isFavorite", out var f) && f.ValueKind == JsonValueKind.True))
            .OrderByDescending(p => p.Favorite).ThenByDescending(p => p.Custom)
            .ThenBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
    }

    /// <summary>Selected preset id of each channel.</summary>
    public async Task<Dictionary<string, string>> SelectedPresets()
    {
        await using var stream = await http.GetStreamAsync(sonar + "/configs/selected");
        using var doc = await JsonDocument.ParseAsync(stream);
        return doc.RootElement.EnumerateArray().ToDictionary(
            c => c.GetProperty("virtualAudioDevice").GetString()!, c => c.GetProperty("id").GetString()!);
    }

    public async Task SelectPreset(string id)
    {
        try { await Put("/configs/" + Uri.EscapeDataString(id) + "/select"); }
        catch (HttpRequestException e) when (e.StatusCode is not null) {
            throw new InvalidDataException(L10n.Current.PresetUnavailable);
        }
    }

    /// <summary>Streamer volumes, keyed like the profile: "vol.monitoring.game" (0 to 1) and "mute.monitoring.game" ("1" or "0").</summary>
    public async Task<Dictionary<string, string>> Levels()
    {
        var v = await Get(sonar + "/volumeSettings/streamer");
        var result = new Dictionary<string, string>();
        void Read(string level, JsonElement node)
        {
            if (!node.TryGetProperty("stream", out var stream)) return;
            foreach (var mix in Profile.Mixes)
                if (stream.TryGetProperty(mix, out var m)) {
                    result[Profile.Volume(mix, level)] = Profile.Format(m.GetProperty("volume").GetDouble());
                    result[Profile.Mute(mix, level)] = Profile.Flag(m.GetProperty("muted").GetBoolean());
                }
        }
        Read("master", v.GetProperty("masters"));
        foreach (var d in v.GetProperty("devices").EnumerateObject()) Read(d.Name, d.Value);
        return result;
    }

    public Task SetVolume(string mix, string level, double volume) =>
        Put($"/volumeSettings/streamer/{mix}/{level}/volume/{Profile.Format(volume)}");

    public Task SetMute(string mix, string level, bool muted) =>
        Put($"/volumeSettings/streamer/{mix}/{level}/isMuted/{(muted ? "true" : "false")}");

    /// <summary>The whole current Sonar state, keyed like a profile.</summary>
    public async Task<Dictionary<string, string>> Snapshot()
    {
        var p = new Dictionary<string, string> { [Profile.Output] = await Current(), [Profile.Mic] = await Current(Mic) };
        foreach (var (channel, id) in await SelectedPresets())
            if (Profile.Channels.Contains(channel)) p[Profile.Eq(channel)] = id;
        foreach (var (key, value) in await Levels()) p[key] = value;
        return p;
    }
}
