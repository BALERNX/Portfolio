
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portfolio.Models;

// REGULAR EXPRESSION PATTERNS
public static class Patterns
{
    public const string CourseCode =
        @"^[A-Z][A-Z0-9-]{1,19}$";

    public const string ImageUrl =
        @"^https?://[^\s]+$";

    public const string VideoUrl =
        @"^https?://(www\.)?(youtube\.com/watch\?v=[A-Za-z0-9_-]{11}(&.*)?|youtu\.be/[A-Za-z0-9_-]{11}(\?.*)?)$";
}

// COURSE MODEL
public class Course
{
    public long CourseId { get; set; }

    [Required(ErrorMessage = "Course code is required.")]
    [StringLength(20)]
    [RegularExpression(
        Patterns.CourseCode,
        ErrorMessage = "Use 2-20 uppercase letters, numbers, or hyphens. Start with a letter."
    )]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "Course title is required.")]
    [StringLength(120)]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Term is required.")]
    [StringLength(50)]
    public string Term { get; set; } = "";

    public string? Description { get; set; }

    public int ProjectCount { get; set; }

    public List<Project> Projects { get; set; } = new();
}

// PROJECT MODEL
public class Project
{
    public long ProjectId { get; set; }

    [Required(ErrorMessage = "Please select a course.")]
    [Range(1, long.MaxValue,
        ErrorMessage = "Please select a valid course.")]
    public long CourseId { get; set; }

    public string? CourseCode { get; set; }

    [Required(ErrorMessage = "Project title is required.")]
    [StringLength(150)]
    public string Title { get; set; } = "";

    public string? Summary { get; set; }

    [Range(2000, 2100,
        ErrorMessage = "Year must be between 2000 and 2100.")]
    public int YearCompleted { get; set; }

    [Required(ErrorMessage = "Please select a project status.")]
    [RegularExpression(
        "^(Done|In progress|Planned)$",
        ErrorMessage = "Choose a valid project status."
    )]
    public string Status { get; set; } = "Done";

    public DateTime? DueDate { get; set; }

    [StringLength(500)]
    [RegularExpression(
        Patterns.VideoUrl,
        ErrorMessage = "Enter a valid YouTube video link."
    )]
    public string? VideoUrl { get; set; }

    [NotMapped]
    public string? ImageUrlsText { get; set; }

    public string? CoverUrl { get; set; }

    public List<ProjectImage> Images { get; set; } = new();

    public int DaysLeft =>
        DueDate.HasValue
            ? (DueDate.Value.Date - DateTime.Today).Days
            : 0;

    public bool IsOverdue =>
        DueDate.HasValue &&
        DueDate.Value.Date < DateTime.Today &&
        Status != "Done";
}

// PROJECT IMAGE MODEL
public class ProjectImage
{
    public long ImageId { get; set; }

    public long ProjectId { get; set; }

    [Required(ErrorMessage = "Image URL is required.")]
    [StringLength(500)]
    [RegularExpression(
        Patterns.ImageUrl,
        ErrorMessage = "Enter a valid HTTP or HTTPS image URL."
    )]
    public string Url { get; set; } = "";

    [Range(0, 32767)]
    public short SortOrder { get; set; }

    public string? ProjectTitle { get; set; }
}
