using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models;

public class Course
{
    public int CourseId { get; set; }

    [Required, StringLength(15)]
    [RegularExpression(@"^[A-Z]{2,8} ?[0-9]{1,4}[A-Z]?$",
        ErrorMessage = "Use capital letters then digits, e.g. PROG 1 or DBMWEB1.")]
    public string Code { get; set; } = "";

    [Required, StringLength(120)]
    public string Title { get; set; } = "";

    [StringLength(30)]
    public string? Term { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    public int ProjectCount { get; set; }
    public List<Project> Projects { get; set; } = new();
}

public class Project
{
    public int ProjectId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a course.")]
    public int CourseId { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = "";

    [StringLength(1000)]
    public string? Summary { get; set; }

    [StringLength(200)]
    public string? VideoUrl { get; set; }

    [Range(2015, 2100)]
    public int YearCompleted { get; set; } = DateTime.Now.Year;

    // Deadline tracking
    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [Required]
    public string Status { get; set; } = "Not started";   // Not started | In progress | Done

    // Filled by queries, not stored
    public string? CourseCode { get; set; }
    public string? CoverUrl { get; set; }
    public int ImageCount { get; set; }
    public string? ImageUrlsText { get; set; }
    public List<ProjectImage> Images { get; set; } = new();

    public bool IsOverdue => DueDate.HasValue && Status != "Done" && DueDate.Value.Date < DateTime.Today;

    public int? DaysLeft => DueDate.HasValue ? (int)(DueDate.Value.Date - DateTime.Today).TotalDays : null;
}

public class ProjectImage
{
    public int ImageId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Enter a project id.")]
    public int ProjectId { get; set; }

    [Required, StringLength(500)]
    public string Url { get; set; } = "";

    [Range(0, short.MaxValue)]
    public int SortOrder { get; set; }
}