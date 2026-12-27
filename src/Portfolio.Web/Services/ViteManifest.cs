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
                    _assets = Read(file);
                    _readAt = changedAt;
                }

                return _assets;
            }
        }
    }

    private static ClientAssets Read(string file)
    {
        using var json = JsonDocument.Parse(File.ReadAllText(file));
        var entry = json.RootElement.GetProperty(Entry);
        return new ClientAssets(
            AddressOf(entry.GetProperty("file")),
            entry.TryGetProperty("css", out var css) ? [.. css.EnumerateArray().Select(AddressOf)] : [],
            json.RootElement.TryGetProperty(MainFont, out var font) ? AddressOf(font.GetProperty("file")) : null);
    }

    private static string AddressOf(JsonElement file) => $"/app/{file.GetString()}";
}

public record ClientAssets(string Script, string[] Styles, string? Font);
