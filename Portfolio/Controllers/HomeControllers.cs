
using Microsoft.AspNetCore.Mvc;
using Portfolio.Data;
using Portfolio.Models;

namespace Portfolio.Controllers;

public class HomeController : Controller
{
    private readonly CourseRepository _courses;
    private readonly ProjectRepository _projects;
    private readonly ProjectImageRepository _images;

    public HomeController(
        CourseRepository courses,
        ProjectRepository projects,
        ProjectImageRepository images)
    {
        _courses = courses;
        _projects = projects;
        _images = images;
    }

    // HOME PAGE
    public async Task<IActionResult> Index()
    {
        var courses = await _courses.GetAllAsync();
        var projects = await _projects.GetAllAsync();

        var vm = new HomeViewModel
        {
            Courses = courses,
            Projects = projects,

            Upcoming = projects
                .Where(p =>
                    p.DueDate.HasValue &&
                    p.Status != "Done")
                .OrderBy(p => p.DueDate)
                .Select(p => new UpcomingProjectItem
                {
                    ProjectId = p.ProjectId,
                    Title = p.Title,
                    CourseCode = p.CourseCode ?? "",
                    DueDate = p.DueDate,

                    DaysLeft = p.DueDate.HasValue
                        ? (p.DueDate.Value.Date - DateTime.Today).Days
                        : 0,

                    IsOverdue =
                        p.DueDate.HasValue &&
                        p.DueDate.Value.Date < DateTime.Today &&
                        p.Status != "Done"
                })
                .ToList()
        };

        return View(vm);
    }

    // COURSE DETAILS
    public async Task<IActionResult> Course(long id)
    {
        var course = await _courses.GetAsync(id);

        if (course == null)
        {
            return NotFound();
        }

        course.Projects = await _projects.GetByCourseAsync(id);

        return View(course);
    }

    // PROJECT DETAILS
    public async Task<IActionResult> Project(long id)
    {
        var project = await _projects.GetAsync(id);

        if (project == null)
        {
            return NotFound();
        }

        project.Images = await _images.ByProjectAsync(id);

        return View(project);
    }

    // GENERAL ERROR PAGE
    public IActionResult Error()
    {
        return View();
    }

    // HTTP STATUS PAGE
    public IActionResult Status(int code = 404)
    {
        Response.StatusCode = code;

        ViewBag.Code = code;

        return View();
    }
}
