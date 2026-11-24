using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers;

[Authorize]
public class CoursesController : Controller
{
    private readonly CourseRepository _repo;
    public CoursesController(CourseRepository repo) => _repo = repo;

    public async Task<IActionResult> Index() => View(await _repo.GetAllAsync());

    public IActionResult Create() => View("Form", new Course());

    [HttpPost, ValidateAntiForgeryToken]
    public Task<IActionResult> Create(Course c) => Save(c);

    public async Task<IActionResult> Edit(int id)
    {
        var c = await _repo.GetAsync(id);
        return c is null ? NotFound() : View("Form", c);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course c)
    {
        if (await _repo.GetAsync(id) is null) return NotFound();
        c.CourseId = id;
        return await Save(c);
    }

    private async Task<IActionResult> Save(Course c)
    {
        if (!ModelState.IsValid) return View("Form", c);
        try
        {
            if (c.CourseId == 0) await _repo.AddAsync(c);
            else await _repo.UpdateAsync(c);
        }
        catch (PostgresException ex)       // 23505 unique, 23514 check ...
        {
            ModelState.AddModelError("", Db.Describe(ex));
            return View("Form", c);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            if (!await _repo.DeleteAsync(id)) return NotFound();
        }
        catch (PostgresException ex)       // 23503: the course still has projects
        {
            TempData["Error"] = Db.Describe(ex);
        }
        return RedirectToAction(nameof(Index));
    }
}