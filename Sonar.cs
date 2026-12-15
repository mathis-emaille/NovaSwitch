using System.Text.Json;

record Output(string Id, string Name);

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

    public async Task<string?> HeadsetOutput() => (await Wireless()).GetProperty("mmDevices")
        .EnumerateArray().Select(id => id.GetString())
        .FirstOrDefault(id => id?.StartsWith("{0.0.0.", StringComparison.Ordinal) == true);

    public async Task<Output[]> Outputs() =>
        (await Get(sonar + "/audioDevices")).EnumerateArray()
        .Where(d => d.GetProperty("dataFlow").GetString() == "render" &&
            d.GetProperty("state").GetString() == "active" && !d.GetProperty("isVad").GetBoolean())
        .Select(d => new Output(d.GetProperty("id").GetString()!, d.GetProperty("friendlyName").GetString()!))
        .OrderBy(d => d.Name).ToArray();

    public async Task<string> Monitor()
    {
        if ((await Get(sonar + "/v1/status")).GetProperty("mode").GetString() != "stream")
            throw new InvalidDataException(L10n.Current.StreamerRequired);
        return (await Get(sonar + "/streamRedirections")).EnumerateArray()
            .Single(d => d.GetProperty("streamRedirectionId").GetString() == "monitoring")
            .GetProperty("deviceId").GetString()!;
    }

    public async Task Select(string id)
    {
        using var response = await http.PutAsync(sonar + "/streamRedirections/monitoring/deviceId/" +
            Uri.EscapeDataString(id), null);
        response.EnsureSuccessStatusCode();
        if (await Monitor() != id) throw new InvalidDataException(L10n.Current.SwitchNotConfirmed);
    }
}
