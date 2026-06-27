using System.ComponentModel.DataAnnotations;

namespace LangLearn.Api.Models;

public class Course
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public ProficiencyLevel Level { get; set; }

    public int LanguageId { get; set; }
    public Language Language { get; set; } = null!;

    public int OrderIndex { get; set; }

    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public ICollection<UserCourseEnrollment> Enrollments { get; set; } = new List<UserCourseEnrollment>();
}
