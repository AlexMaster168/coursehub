using System.ComponentModel.DataAnnotations;

namespace LangLearn.Api.Models;

public enum LessonType
{
    Video, Flashcards, Quiz, Reading, Grammar, Listening, Matching, FillInBlank
}

public class Lesson
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public LessonType Type { get; set; }

    [MaxLength(500)]
    public string? VideoUrl { get; set; }

    [MaxLength(500)]
    public string? ContentUrl { get; set; }

    public int DurationMinutes { get; set; }

    public int OrderIndex { get; set; }

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public ICollection<WordCard> WordCards { get; set; } = new List<WordCard>();
    public ICollection<UserLessonProgress> UserProgresses { get; set; } = new List<UserLessonProgress>();
}
