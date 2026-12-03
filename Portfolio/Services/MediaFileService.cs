namespace Portfolio.Services;

// Saves uploaded images/videos under wwwroot/uploads and deletes them again.
public class MediaFileService
{
    private static readonly string[] ImageExt = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private static readonly string[] VideoExt = { ".mp4", ".webm" };

    public const long MaxImageBytes = 5L * 1024 * 1024;     // 5 MB
    public const long MaxVideoBytes = 100L * 1024 * 1024;   // 100 MB

    private readonly IWebHostEnvironment _env;

    public MediaFileService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public Task<(string? Url, string? Error)> SaveImageAsync(IFormFile file) =>
        SaveAsync(file, "images", ImageExt, MaxImageBytes);

    public Task<(string? Url, string? Error)> SaveVideoAsync(IFormFile file) =>
        SaveAsync(file, "videos", VideoExt, MaxVideoBytes);

    private async Task<(string? Url, string? Error)> SaveAsync(
        IFormFile file, string folder, string[] allowed, long maxBytes)
    {
        if (file.Length == 0)
            return (null, $"\"{file.FileName}\" is empty.");

        if (file.Length > maxBytes)
            return (null, $"\"{file.FileName}\" is too large (maximum {maxBytes / 1024 / 1024} MB).");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowed.Contains(ext))
            return (null, $"\"{file.FileName}\" is not allowed. Use: {string.Join(", ", allowed)}.");

        var dir = Path.Combine(_env.WebRootPath, "uploads", folder);
        Directory.CreateDirectory(dir);

        // Never trust the uploaded name: use a random one.
        var name = $"{Guid.NewGuid():N}{ext}";
        await using (var fs = File.Create(Path.Combine(dir, name)))
            await file.CopyToAsync(fs);

        return ($"/uploads/{folder}/{name}", null);
    }

    // Removes the file only when the URL points into our own uploads folder.
    public void DeleteIfLocal(string? url)
    {
        if (string.IsNullOrEmpty(url)) return;

        string folder;
        if (url.StartsWith("/uploads/images/")) folder = "images";
        else if (url.StartsWith("/uploads/videos/")) folder = "videos";
        else return;

        var path = Path.Combine(_env.WebRootPath, "uploads", folder, Path.GetFileName(url));
        if (File.Exists(path)) File.Delete(path);
    }
}
