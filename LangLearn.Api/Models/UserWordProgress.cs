namespace LangLearn.Api.Models;

public class UserWordProgress
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int WordCardId { get; set; }
    public WordCard WordCard { get; set; } = null!;

    public int CorrectCount { get; set; }
    public int IncorrectCount { get; set; }

    public int SRSLevel { get; set; }

    public DateTime? NextReviewAt { get; set; }

    public DateTime LastReviewedAt { get; set; } = DateTime.UtcNow;
}
