using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.FileSystemGlobbing.Internal;
using Npgsql;
using Portfolio.Data;
using Portfolio.Models;
using System.Text.RegularExpressions;

namespace Portfolio.Controllers;

[Authorize]
public class ProjectsController : Controller
{
    private readonly ProjectRepository _projects;
    private readonly CourseRepository _courses;

    public ProjectsController(ProjectRepository projects, CourseRepository courses)
    {
        _projects = projects; _courses = courses;
    }

    public async Task<IActionResult> Index() => View(await _projects.GetAllAsync());

    public Task<IActionResult> Create() => ShowForm(new Project());

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Create(Project p) => Save(p);

    public async Task<IActionResult> Edit(int id)
    {
        var p = await _projects.GetAsync(id);
        return p is null ? NotFound() : await ShowForm(p);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Project p)
    {
        if (await _projects.GetAsync(id) is null) return NotFound();
        p.ProjectId = id;
        return await Save(p);
    }

    private async Task<IActionResult> Save(Project p)
    {
        // Regex #1, on the server: every image URL, line by line
        var urls = (p.ImageUrlsText ?? "")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
        for (int i = 0; i < urls.Count; i++)
        {
            if (!Regex.IsMatch(urls[i], Patterns.ImageUrl, RegexOptions.IgnoreCase))
                ModelState.AddModelError(nameof(Project.ImageUrlsText),
                    $"Line {i + 1} is not a valid image link: {urls[i]}");
        }

        if (!ModelState.IsValid) return await ShowForm(p);

        try
        {
            await _projects.SaveAsync(p, urls);   // one transaction
        }
        catch (PostgresException ex)              // e.g. the same URL twice -> 23505, nothing saved
        {
            ModelState.AddModelError("", Db.Describe(ex));
            return await ShowForm(p);
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> ShowForm(Project p)
    {
        ViewBag.Courses = new SelectList(await _courses.GetAllAsync(), "CourseId", "Code", p.CourseId);
        return View("Form", p);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            if (!await _projects.DeleteAsync(id)) return NotFound();
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = Db.Describe(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}