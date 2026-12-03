
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Portfolio.Data;
using Portfolio.Models;
using Portfolio.Services;

namespace Portfolio.Controllers;

// Add and delete a project's images and video.
[Authorize]
public class MediaController : Controller
{
    private readonly ProjectRepository _projects;
    private readonly ProjectImageRepository _images;
    private readonly MediaRepository _media;
    private readonly MediaFileService _files;

    public MediaController(
        ProjectRepository projects,
        ProjectImageRepository images,
        MediaRepository media,
        MediaFileService files)
    {
        _projects = projects;
        _images = images;
        _media = media;
        _files = files;
    }

    // GET /Media/Index/5
    [HttpGet]
    public async Task<IActionResult> Index(long id)
    {
        var project = await _projects.GetAsync(id);
        if (project is null) return NotFound();

        return View(new MediaPageModel
        {
            Project = project,
            Images = await _images.ByProjectAsync(id),
            VideoFileUrl = await _media.GetVideoFileAsync(id)
        });
    }

    // ---------- Images ----------

    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(60_000_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 60_000_000)]
    public async Task<IActionResult> AddImages(long id, string? imageUrl, List<IFormFile>? files)
    {
        if (await _projects.GetAsync(id) is null) return NotFound();

        var errors = new List<string>();
        int added = 0;

        int nextOrder = (await _images.ByProjectAsync(id))
            .Select(i => (int)i.SortOrder).DefaultIfEmpty(-1).Max() + 1;

        // 1) a pasted URL
        if (!string.IsNullOrWhiteSpace(imageUrl))
        {
            var url = imageUrl.Trim();

            if (!Regex.IsMatch(url, @"^https?://\S+$", RegexOptions.IgnoreCase))
            {
                errors.Add("The image URL must start with http:// or https://.");
            }
            else
            {
                try
                {
                    await _images.AddAsync(new ProjectImage
                    { ProjectId = id, Url = url, SortOrder = (short)nextOrder++ });
                    added++;
                }
                catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
                {
                    errors.Add("That image URL is already on this project.");
                }
                catch (PostgresException ex)
                {
                    errors.Add(Db.Describe(ex));
                }
            }
        }

        // 2) uploaded files
        foreach (var file in files ?? new List<IFormFile>())
        {
            var (url, error) = await _files.SaveImageAsync(file);
            if (error is not null) { errors.Add(error); continue; }

            try
            {
                await _images.AddAsync(new ProjectImage
                { ProjectId = id, Url = url!, SortOrder = (short)nextOrder++ });
                added++;
            }
            catch (PostgresException ex)
            {
                _files.DeleteIfLocal(url);      // do not leave an orphan file
                errors.Add(Db.Describe(ex));
            }
        }

        if (added == 0 && errors.Count == 0)
            errors.Add("Choose an image file or paste an image URL first.");

        if (added > 0) TempData["Success"] = $"{added} image(s) added.";
        if (errors.Count > 0) TempData["Error"] = string.Join(" ", errors);

        return RedirectToAction(nameof(Index), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteImage(long id, long imageId)
    {
        var image = await _images.GetAsync(imageId);

        if (image is not null && image.ProjectId == id)
        {
            await _images.DeleteAsync(imageId);
            _files.DeleteIfLocal(image.Url);
            TempData["Success"] = "Image deleted.";
        }

        return RedirectToAction(nameof(Index), new { id });
    }

    // ---------- Video ----------

    [HttpPost, ValidateAntiForgeryToken]
    [RequestSizeLimit(105_000_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 105_000_000)]
    public async Task<IActionResult> SaveVideo(long id, string? videoUrl, IFormFile? videoFile)
    {
        if (await _projects.GetAsync(id) is null) return NotFound();

        var oldFile = await _media.GetVideoFileAsync(id);

        try
        {
            if (videoFile is { Length: > 0 })
            {
                var (url, error) = await _files.SaveVideoAsync(videoFile);
                if (error is not null)
                {
                    TempData["Error"] = error;
                    return RedirectToAction(nameof(Index), new { id });
                }

                await _media.SetVideoAsync(id, null, url);
            }
            else if (!string.IsNullOrWhiteSpace(videoUrl))
            {
                var link = videoUrl.Trim();

                if (!Regex.IsMatch(link, Patterns.VideoUrl, RegexOptions.IgnoreCase))
                {
                    TempData["Error"] = "Enter a valid YouTube video link.";
                    return RedirectToAction(nameof(Index), new { id });
                }

                await _media.SetVideoAsync(id, link, null);
            }
            else
            {
                TempData["Error"] = "Choose a video file or paste a YouTube link first.";
                return RedirectToAction(nameof(Index), new { id });
            }
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = Db.Describe(ex);
            return RedirectToAction(nameof(Index), new { id });
        }

        _files.DeleteIfLocal(oldFile);           // the replaced uploaded video, if any
        TempData["Success"] = "Video saved.";
        return RedirectToAction(nameof(Index), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveVideo(long id)
    {
        if (await _projects.GetAsync(id) is null) return NotFound();

        var oldFile = await _media.GetVideoFileAsync(id);

        await _media.SetVideoAsync(id, null, null);
        _files.DeleteIfLocal(oldFile);

        TempData["Success"] = "Video removed.";
        return RedirectToAction(nameof(Index), new { id });
    }
}
