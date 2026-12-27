using System.Text.Json;

namespace Portfolio.Web.Services;

public class ViteManifest(IWebHostEnvironment environment)
{
    private const string Entry = "src/main.tsx";
    private const string MainFont = "src/assets/fonts/archivo-latin-wdth-normal.woff2";
    private readonly Lock _lock = new();
    private DateTime _readAt;
    private ClientAssets? _assets;

    public ClientAssets? Current
    {
        get
        {
            var file = Path.Combine(environment.ContentRootPath, "wwwroot", "app", "manifest.json");
            if (!File.Exists(file))
            {
                return null;
            }

            lock (_lock)
            {
                var changedAt = File.GetLastWriteTimeUtc(file);
                if (_assets is null || changedAt != _readAt)
                {
                    using var json = JsonDocument.Parse(File.ReadAllText(file));
                    var entry = json.RootElement.GetProperty(Entry);
                    _assets = new ClientAssets(
                        $"/app/{entry.GetProperty("file").GetString()}",
                        entry.TryGetProperty("css", out var css)
                            ? css.EnumerateArray().Select(c => $"/app/{c.GetString()}").ToArray()
                            : [],
                        json.RootElement.TryGetProperty(MainFont, out var font)
                            ? $"/app/{font.GetProperty("file").GetString()}"
                            : null);
                    _readAt = changedAt;
                }

                return _assets;
            }
        }
    }
}

public record ClientAssets(string Script, string[] Styles, string? Font);
