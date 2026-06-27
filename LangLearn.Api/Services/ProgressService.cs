using LangLearn.Api.Data;
using LangLearn.Api.DTOs;
using LangLearn.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LangLearn.Api.Services;

public class ProgressService
{
    private readonly AppDbContext _db;

    public ProgressService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<UserWordProgress> ReviewWordAsync(int userId, int wordCardId, bool isCorrect)
    {
        var progress = await _db.UserWordProgresses
            .FirstOrDefaultAsync(p => p.UserId == userId && p.WordCardId == wordCardId);

        if (progress == null)
        {
            progress = new UserWordProgress
            {
                UserId = userId,
                WordCardId = wordCardId,
                CorrectCount = isCorrect ? 1 : 0,
                IncorrectCount = isCorrect ? 0 : 1,
                SRSLevel = isCorrect ? 1 : 0,
                NextReviewAt = CalculateNextReview(isCorrect ? 1 : 0),
                LastReviewedAt = DateTime.UtcNow
            };
            _db.UserWordProgresses.Add(progress);
        }
        else
        {
            progress.CorrectCount += isCorrect ? 1 : 0;
            progress.IncorrectCount += isCorrect ? 0 : 1;
            progress.SRSLevel = isCorrect ? progress.SRSLevel + 1 : 0;
            progress.NextReviewAt = CalculateNextReview(progress.SRSLevel);
            progress.LastReviewedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        return progress;
    }

    private static DateTime? CalculateNextReview(int srsLevel)
    {
        return srsLevel switch
        {
            0 => DateTime.UtcNow.AddMinutes(10),
            1 => DateTime.UtcNow.AddHours(1),
            2 => DateTime.UtcNow.AddHours(6),
            3 => DateTime.UtcNow.AddHours(24),
            4 => DateTime.UtcNow.AddDays(3),
            5 => DateTime.UtcNow.AddDays(7),
            6 => DateTime.UtcNow.AddDays(14),
            _ => DateTime.UtcNow.AddDays(30)
        };
    }

    public async Task<DashboardDto> GetDashboardAsync(int userId)
    {
        var enrollments = await _db.UserCourseEnrollments
            .Include(e => e.Course)
                .ThenInclude(c => c.Lessons)
            .Where(e => e.UserId == userId)
            .ToListAsync();

        var lessonProgresses = await _db.UserLessonProgresses
            .Where(p => p.UserId == userId)
            .ToListAsync();

        var wordProgresses = await _db.UserWordProgresses
            .Where(p => p.UserId == userId)
            .ToListAsync();

        var wordsToReview = wordProgresses
            .Count(w => w.NextReviewAt <= DateTime.UtcNow);

        return new DashboardDto(
            TotalCoursesEnrolled: enrollments.Count,
            TotalLessonsCompleted: lessonProgresses.Count(p => p.IsCompleted),
            TotalWordsLearned: wordProgresses.Count,
            TotalWordsToReview: wordsToReview,
            RecentEnrollments: enrollments
                .OrderByDescending(e => e.EnrolledAt)
                .Take(5)
                .Select(e => new EnrollmentDto(
                    e.Id, e.CourseId, e.Course.Title,
                    e.EnrolledAt, e.IsCompleted, e.CompletedLessons,
                    e.Course.Lessons.Count
                ))
                .ToList()
        );
    }

    public async Task<UserStatsDto> GetUserStatsAsync(int userId)
    {
        var lessonProgresses = await _db.UserLessonProgresses
            .Where(p => p.UserId == userId)
            .ToListAsync();

        var wordProgresses = await _db.UserWordProgresses
            .Where(p => p.UserId == userId)
            .ToListAsync();

        var totalXP = lessonProgresses.Sum(p => p.Score);

        return new UserStatsDto(
            TotalLessonsCompleted: lessonProgresses.Count(p => p.IsCompleted),
            TotalWordsLearned: wordProgresses.Count,
            CurrentStreak: CalculateStreak(lessonProgresses),
            TotalXP: totalXP
        );
    }

    private static int CalculateStreak(List<UserLessonProgress> progresses)
    {
        if (!progresses.Any()) return 0;

        var dates = progresses
            .Where(p => p.IsCompleted)
            .Select(p => p.CompletedAt.Date)
            .Distinct()
            .OrderByDescending(d => d)
            .ToList();

        if (!dates.Any()) return 0;

        var today = DateTime.UtcNow.Date;
        var streak = 0;
        var expectedDate = today;

        foreach (var date in dates)
        {
            if (date == expectedDate)
            {
                streak++;
                expectedDate = expectedDate.AddDays(-1);
            }
            else if (date < expectedDate)
            {
                break;
            }
        }

        return streak;
    }
}
