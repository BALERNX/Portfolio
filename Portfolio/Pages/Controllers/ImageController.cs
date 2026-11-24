using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Npgsql;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers;

[Authorize]
public class ImagesController : Controller
{
    private readonly ProjectImageRepository _images;
    private readonly ProjectRepository _projects;

    public ImagesController(ProjectImageRepository images, ProjectRepository projects)
    {
        _images = images; _projects = projects;
    }

    public async Task<IActionResult> Index() => View(await _images.GetAllAsync());

    public Task<IActionResult> Create() => ShowForm(new ProjectImage());

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Create(ProjectImage img) => Save(img);

    public async Task<IActionResult> Edit(int id)
    {
        var img = await _images.GetAsync(id);
        return img is null ? NotFound() : await ShowForm(img);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProjectImage img)
    {
        if (await _images.GetAsync(id) is null) return NotFound();
        img.ImageId = id;
        return await Save(img);
    }

    private async Task<IActionResult> Save(ProjectImage img)
    {
        if (!ModelState.IsValid) return await ShowForm(img);
        try
        {
            if (img.ImageId == 0) await _images.AddAsync(img);
            else await _images.UpdateAsync(img);
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", Db.Describe(ex));
            return await ShowForm(img);
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> ShowForm(ProjectImage img)
    {
        ViewBag.Projects = new SelectList(await _projects.GetAllAsync(), "ProjectId", "Title", img.ProjectId);
        return View("Form", img);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            if (!await _images.DeleteAsync(id)) return NotFound();
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = Db.Describe(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}