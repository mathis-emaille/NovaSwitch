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

    async Task<JsonElement> Wireless()
    {
        var devices = await Get(engine + "/v1/wirelessDeviceConnectionStatus");
        return devices.GetProperty("devices").EnumerateArray().Single(d =>
            d.GetProperty("deviceName").GetString() == "arctis_nova_pro_wireless_tx");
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
