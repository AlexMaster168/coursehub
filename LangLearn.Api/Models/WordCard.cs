using System.ComponentModel.DataAnnotations;

namespace LangLearn.Api.Models;

public class WordCard
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Word { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Translation { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ExampleSentence { get; set; }

    [MaxLength(500)]
    public string? ExampleTranslation { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(200)]
    public string? Phonetic { get; set; }

    [MaxLength(200)]
    public string? AudioUrl { get; set; }

    [MaxLength(500)]
    public string? Distractors { get; set; }

    public int LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;

    public ICollection<UserWordProgress> UserProgresses { get; set; } = new List<UserWordProgress>();
}
