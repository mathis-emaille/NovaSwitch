using System.Diagnostics;
using System.Globalization;
using System.Net.Http.Json;
using System.Reflection;
using System.Security.Cryptography;

sealed class OnlineServices
{
    const string Repository = "mathis-emaille/NovaSwitch";
    const string Asset = "NovaSwitch-Setup.exe";
    static readonly Version Current = Assembly.GetExecutingAssembly().GetName().Version!;
    readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public OnlineServices() => http.DefaultRequestHeaders.UserAgent.ParseAdd("NovaSwitch/" + Current.ToString(3));

    public async Task Ping(Guid id)
    {
        using var response = await http.PostAsJsonAsync(
            "https://youtube-music-desktop-telemetry.mathis-emaille.workers.dev/ping",
            new { app = "novaswitch", id, version = Current.ToString(3), lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName });
        response.EnsureSuccessStatusCode();
    }

    public async Task<Update?> Check()
    {
        using var response = await http.GetAsync($"https://api.github.com/repos/{Repository}/releases/latest");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        using var document = await System.Text.Json.JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var release = document.RootElement;
        string? tag = release.GetProperty("tag_name").GetString();
        if (tag is null || !tag.StartsWith('v') || !Version.TryParse(tag[1..], out var version) || version.Build < 0 || version.Revision >= 0 ||
            new Version(version.Major, version.Minor, version.Build, 0) <= Current) return null;
        foreach (var asset in release.GetProperty("assets").EnumerateArray())
        {
            if (asset.GetProperty("name").GetString() != Asset ||
                !asset.TryGetProperty("digest", out var value)) continue;
            var digest = value.GetString();
            if (digest is { Length: 71 } && digest.StartsWith("sha256:"))
                return new Update(tag, digest[7..]);
        }
        throw new InvalidDataException("Le fichier de mise à jour ou son empreinte est absent.");
    }

    public async Task Install(Update update)
    {
        string folder = Path.Combine(Path.GetTempPath(), "NovaSwitch", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        string file = Path.Combine(folder, Asset);
        try {
            string url = $"https://github.com/{Repository}/releases/download/{Uri.EscapeDataString(update.Tag)}/{Asset}";
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
            using var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
            response.EnsureSuccessStatusCode();
            await using (var output = File.Create(file))
                await response.Content.CopyToAsync(output, timeout.Token);
            await using (var input = File.OpenRead(file))
            {
                string hash = Convert.ToHexString(await SHA256.HashDataAsync(input, timeout.Token));
                if (!hash.Equals(update.Hash, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("L’empreinte de la mise à jour est incorrecte.");
            }
            Process.Start(new ProcessStartInfo(file) { UseShellExecute = true });
        }
        catch {
            Directory.Delete(folder, true);
            throw;
        }
    }
}

record Update(string Tag, string Hash);
