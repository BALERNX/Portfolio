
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

    public ImagesController(
        ProjectImageRepository images,
        ProjectRepository projects)
    {
        _images = images;
        _projects = projects;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _images.GetAllAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return await ShowForm(new ProjectImage());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectImage image)
    {
        if (!ModelState.IsValid)
            return await ShowForm(image);

        try
        {
            await _images.AddAsync(image);
            TempData["Success"] = "Image added successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", Db.Describe(ex));
            return await ShowForm(image);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var image = await _images.GetAsync(id);

        if (image is null)
            return NotFound();

        return await ShowForm(image);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, ProjectImage image)
    {
        if (await _images.GetAsync(id) is null)
            return NotFound();

        image.ImageId = id;

        if (!ModelState.IsValid)
            return await ShowForm(image);

        try
        {
            await _images.UpdateAsync(image);
            TempData["Success"] = "Image updated successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", Db.Describe(ex));
            return await ShowForm(image);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        try
        {
            if (!await _images.DeleteAsync(id))
                return NotFound();

            TempData["Success"] = "Image deleted successfully.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = Db.Describe(ex);
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> ShowForm(ProjectImage image)
    {
        ViewBag.Projects = new SelectList(
            await _projects.GetAllAsync(),
            "ProjectId",
            "Title",
            image.ProjectId);

        return View("Form", image);
    }
}
