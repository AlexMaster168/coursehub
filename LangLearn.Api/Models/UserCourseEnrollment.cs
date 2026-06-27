namespace LangLearn.Api.Models;

public class UserCourseEnrollment
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    public bool IsCompleted { get; set; }

    public int CompletedLessons { get; set; }
}
