using Microsoft.Extensions.Options;
using Portfolio.Core.Rules;

namespace Portfolio.Web.Services;

public class FileStore
{
    public const int MaxImageBytes = 5 * 1024 * 1024;
    public const int MaxCvBytes = 10 * 1024 * 1024;

    public FileStore(IOptions<StorageOptions> options, IWebHostEnvironment environment)
    {
        Root = Path.GetFullPath(options.Value.Path, environment.ContentRootPath);
        MediaFolder = Directory.CreateDirectory(Path.Combine(Root, "media")).FullName;
        DocumentFolder = Directory.CreateDirectory(Path.Combine(Root, "documents")).FullName;
        KeyFolder = Directory.CreateDirectory(Path.Combine(Root, "keys")).FullName;
    }

    public string Root { get; }
    public string MediaFolder { get; }
    public string DocumentFolder { get; }
    public string KeyFolder { get; }
    public string DatabaseFile => Path.Combine(Root, "portfolio.db");

    public async Task<(string FileName, ImageInfo Info)?> SaveImageAsync(IFormFile upload, CancellationToken cancellation)
    {
        var bytes = await ReadAsync(upload, cancellation);
        if (ImageInfo.Read(bytes) is not { } info)
        {
            return null;
        }

        var name = $"{Guid.NewGuid():N}{info.Extension}";
        await File.WriteAllBytesAsync(Path.Combine(MediaFolder, name), bytes, cancellation);
        return (name, info);
    }

    public async Task<string?> SaveCvAsync(IFormFile upload, CancellationToken cancellation)
    {
        var bytes = await ReadAsync(upload, cancellation);
        if (!bytes.AsSpan().StartsWith("%PDF-"u8))
        {
            return null;
        }

        var name = $"{Guid.NewGuid():N}.pdf";
        await File.WriteAllBytesAsync(Path.Combine(DocumentFolder, name), bytes, cancellation);
        return name;
    }

    public void DeleteImage(string fileName) => File.Delete(Path.Combine(MediaFolder, Path.GetFileName(fileName)));

    public void DeleteCv(string fileName) => File.Delete(Path.Combine(DocumentFolder, Path.GetFileName(fileName)));

    public string CvPath(string fileName) => Path.Combine(DocumentFolder, Path.GetFileName(fileName));

    public void CopySeedFiles(string seedFolder)
    {
        foreach (var file in Directory.EnumerateFiles(seedFolder))
        {
            var folder = Path.GetExtension(file) == ".pdf" ? DocumentFolder : MediaFolder;
            File.Copy(file, Path.Combine(folder, Path.GetFileName(file)), overwrite: true);
        }
    }

    private static async Task<byte[]> ReadAsync(IFormFile upload, CancellationToken cancellation)
    {
        using var memory = new MemoryStream();
        await upload.CopyToAsync(memory, cancellation);
        return memory.ToArray();
    }
}
