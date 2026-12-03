using System.Text.RegularExpressions;

namespace Portfolio.Models;

// Everything the Media page shows for one project.
public class MediaPageModel
{
    public Project Project { get; set; } = new();
    public List<ProjectImage> Images { get; set; } = new();
    public string? VideoFileUrl { get; set; }

    public string? YouTubeEmbedUrl
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Project.VideoUrl)) return null;

            var m = Regex.Match(Project.VideoUrl,
                @"(?:youtube\.com/watch\?v=|youtu\.be/)([A-Za-z0-9_-]{11})");

            return m.Success ? $"https://www.youtube.com/embed/{m.Groups[1].Value}" : null;
        }
    }
}
