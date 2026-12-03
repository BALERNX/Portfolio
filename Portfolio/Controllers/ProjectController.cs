
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Npgsql;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers;

[Authorize]
public class ProjectsController : Controller
{
    private readonly ProjectRepository _projects;
    private readonly CourseRepository _courses;
    private readonly ProjectImageRepository _images;

    public ProjectsController(
        ProjectRepository projects,
        CourseRepository courses,
        ProjectImageRepository images)
    {
        _projects = projects;
        _courses = courses;
        _images = images;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _projects.GetAllAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return await ShowForm(new Project());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Project project)
    {
        return await Save(project);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var project = await _projects.GetAsync(id);

        if (project is null)
            return NotFound();

        project.Images = await _images.ByProjectAsync(id);

        project.ImageUrlsText = string.Join(
            Environment.NewLine,
            project.Images.Select(i => i.Url));

        return await ShowForm(project);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, Project project)
    {
        if (await _projects.GetAsync(id) is null)
            return NotFound();

        project.ProjectId = id;

        return await Save(project);
    }

    private async Task<IActionResult> Save(Project project)
    {
        var urls = (project.ImageUrlsText ?? "")
            .Split('\n',
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries)
            .ToList();

        // Check every image URL separately.
        for (int i = 0; i < urls.Count; i++)
        {
            if (!Regex.IsMatch(
                urls[i],
                Patterns.ImageUrl,
                RegexOptions.IgnoreCase))
            {
                ModelState.AddModelError(
                    nameof(Project.ImageUrlsText),
                    $"Image line {i + 1} is invalid.");
            }
        }

        if (!ModelState.IsValid)
            return await ShowForm(project);

        try
        {
            await _projects.SaveAsync(project, urls);

            TempData["Success"] =
                "Project and images saved successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", Db.Describe(ex));
            return await ShowForm(project);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return await ShowForm(project);
        }
    }

    private async Task<IActionResult> ShowForm(Project project)
    {
        ViewBag.Courses = new SelectList(
            await _courses.GetAllAsync(),
            "CourseId",
            "Code",
            project.CourseId);

        return View("Form", project);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        try
        {
            if (!await _projects.DeleteAsync(id))
                return NotFound();

            TempData["Success"] =
                "Project deleted successfully.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = Db.Describe(ex);
        }

        return RedirectToAction(nameof(Index));
    }
}
