
namespace Portfolio.Models;

public class HomeViewModel
{
    public List<Course> Courses { get; set; } = new();

    public List<Project> Projects { get; set; } = new();

    public List<UpcomingProjectItem> Upcoming { get; set; } = new();
}

public class UpcomingProjectItem
{
    public long ProjectId { get; set; }

    public string Title { get; set; } = "";

    public string CourseCode { get; set; } = "";

    public DateTime? DueDate { get; set; }

    public int DaysLeft { get; set; }

    public bool IsOverdue { get; set; }
}
