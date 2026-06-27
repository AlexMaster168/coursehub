using System.ComponentModel.DataAnnotations;

namespace LangLearn.Api.Models;

public enum ProficiencyLevel
{
    A1, A2, B1, B2, C1, C2
}

public class Language
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? FlagEmoji { get; set; }

    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
