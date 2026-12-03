
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers;

[Authorize]
public class CoursesController : Controller
{
    private readonly CourseRepository _courses;

    public CoursesController(CourseRepository courses)
    {
        _courses = courses;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _courses.GetAllAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Form", new Course());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course)
    {
        if (!ModelState.IsValid)
            return View("Form", course);

        try
        {
            await _courses.AddAsync(course);
            TempData["Success"] = "Course added successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", Db.Describe(ex));
            return View("Form", course);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id)
    {
        var course = await _courses.GetAsync(id);

        if (course is null)
            return NotFound();

        return View("Form", course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, Course course)
    {
        if (await _courses.GetAsync(id) is null)
            return NotFound();

        course.CourseId = id;

        if (!ModelState.IsValid)
            return View("Form", course);

        try
        {
            await _courses.UpdateAsync(course);
            TempData["Success"] = "Course updated successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (PostgresException ex)
        {
            ModelState.AddModelError("", Db.Describe(ex));
            return View("Form", course);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        try
        {
            if (!await _courses.DeleteAsync(id))
                return NotFound();

            TempData["Success"] = "Course deleted successfully.";
        }
        catch (PostgresException ex)
        {
            TempData["Error"] = Db.Describe(ex);
        }

        return RedirectToAction(nameof(Index));
    }
}
