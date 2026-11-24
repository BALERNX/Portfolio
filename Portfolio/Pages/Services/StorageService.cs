using System.Net.Http.Headers;
namespace Portfolio.Data;

// Uploads an image to a PUBLIC Supabase Storage bucket and returns its public URL.
public class StorageService(HttpClient http, IConfiguration cfg)
{
    static readonly string[] Allowed = [".png", ".jpg", ".jpeg", ".gif", ".webp", ".svg"];

    public async Task<string> UploadAsync(IFormFile file)
    {
        var url = cfg["Supabase:Url"]?.TrimEnd('/');
        var key = cfg["Supabase:ServiceKey"];
        var bucket = cfg["Supabase:Bucket"] ?? "portfolio-images";
        if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(key))
            throw new InvalidOperationException("Uploads are not set up. Set Supabase:Url and Supabase:ServiceKey.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Allowed.Contains(ext)) throw new InvalidOperationException("Upload a .png, .jpg, .jpeg, .gif, .webp or .svg file.");
        if (file.Length > 5_000_000) throw new InvalidOperationException("The file is larger than 5 MB.");

        var name = $"{Guid.NewGuid():N}{ext}";
        using var content = new StreamContent(file.OpenReadStream());
        content.Headers.ContentType = new MediaTypeHeaderValue(string.IsNullOrEmpty(file.ContentType) ? "application/octet-stream" : file.ContentType);
        using var req = new HttpRequestMessage(HttpMethod.Post, $"{url}/storage/v1/object/{bucket}/{name}") { Content = content };
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
        req.Headers.Add("apikey", key);

        using var res = await http.SendAsync(req);
        if (!res.IsSuccessStatusCode) throw new HttpRequestException("Supabase Storage refused the upload. Check the bucket name and service key.");
        return $"{url}/storage/v1/object/public/{bucket}/{name}";
    }
}
