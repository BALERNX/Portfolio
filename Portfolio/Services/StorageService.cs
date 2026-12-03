
using System.Text.RegularExpressions;

namespace Portfolio.Services;

public class StorageService
{
    public bool IsValidImageUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return false;

        return Regex.IsMatch(
            url.Trim(),
            Portfolio.Models.Patterns.ImageUrl,
            RegexOptions.IgnoreCase);
    }

    public string NormalizeUrl(string url)
    {
        return url.Trim();
    }
}
