using Microsoft.AspNetCore.Mvc;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers;

public class HomeController : Controller
{
    private readonly CourseRepository _courses;
    private readonly ProjectRepository _projects;
    private readonly ProjectImageRepository _images;

    public HomeController(CourseRepository courses, ProjectRepository projects, ProjectImageRepository images)
    {
        _courses = courses; _projects = projects; _images = images;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new HomeViewModel
        {
            Courses = await _courses.GetAllAsync(),
            Projects = await _projects.GetAllAsync()
        };
        vm.Upcoming = vm.Projects.Where(p => p.DueDate.HasValue && p.Status != "Done")
                                 .OrderBy(p => p.DueDate).ToList();
        return View(vm);
    }

    public async Task<IActionResult> Course(int id)
    {
        var c = await _courses.GetAsync(id);
        if (c is null) return NotFound();
        c.Projects = await _projects.GetByCourseAsync(id);
        return View(c);
    }

    public async Task<IActionResult> Project(int id)
    {
        var p = await _projects.GetAsync(id);
        if (p is null) return NotFound();
        p.Images = await _images.ByProjectAsync(id);
        return View(p);
    }

    public IActionResult Error() => View();

    public IActionResult Status(int code = 404)
    {
        ViewBag.Code = code;
        return View();
    }
}