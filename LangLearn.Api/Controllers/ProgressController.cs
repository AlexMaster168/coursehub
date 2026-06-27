using System.Security.Claims;
using LangLearn.Api.Data;
using LangLearn.Api.DTOs;
using LangLearn.Api.Models;
using LangLearn.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LangLearn.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProgressController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly ProgressService _progress;

    public ProgressController(AppDbContext db, ProgressService progress)
    {
        _db = db;
        _progress = progress;
    }

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("dashboard")]
    public async Task<DashboardDto> GetDashboard()
    {
        return await _progress.GetDashboardAsync(UserId);
    }

    [HttpGet("stats")]
    public async Task<UserStatsDto> GetStats()
    {
        return await _progress.GetUserStatsAsync(UserId);
    }

    [HttpPost("enroll")]
    public async Task<IActionResult> Enroll([FromBody] EnrollRequest request)
    {
        var exists = await _db.UserCourseEnrollments
            .AnyAsync(e => e.UserId == UserId && e.CourseId == request.CourseId);

        if (exists) return BadRequest(new { error = "Already enrolled" });

        _db.UserCourseEnrollments.Add(new Models.UserCourseEnrollment
        {
            UserId = UserId,
            CourseId = request.CourseId
        });

        var wordCards = await _db.WordCards
            .Where(w => w.Lesson.CourseId == request.CourseId)
            .ToListAsync();

        var existingProgress = await _db.UserWordProgresses
            .Where(p => p.UserId == UserId && wordCards.Select(w => w.Id).Contains(p.WordCardId))
            .Select(p => p.WordCardId)
            .ToListAsync();

        var now = DateTime.UtcNow;
        foreach (var card in wordCards.Where(w => !existingProgress.Contains(w.Id)))
        {
            _db.UserWordProgresses.Add(new Models.UserWordProgress
            {
                UserId = UserId,
                WordCardId = card.Id,
                CorrectCount = 0,
                IncorrectCount = 0,
                SRSLevel = 0,
                NextReviewAt = now,
                LastReviewedAt = now
            });
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "Enrolled successfully", wordsAdded = wordCards.Count - existingProgress.Count });
    }

    [HttpGet("enrollments")]
    public async Task<List<EnrollmentDto>> GetEnrollments()
    {
        return await _db.UserCourseEnrollments
            .Include(e => e.Course)
                .ThenInclude(c => c.Lessons)
            .Where(e => e.UserId == UserId)
            .OrderByDescending(e => e.EnrolledAt)
            .Select(e => new EnrollmentDto(
                e.Id, e.CourseId, e.Course.Title,
                e.EnrolledAt, e.IsCompleted, e.CompletedLessons,
                e.Course.Lessons.Count
            ))
            .ToListAsync();
    }

    [HttpGet("course/{courseId}")]
    public async Task<ActionResult<CourseProgressDto>> GetCourseProgress(int courseId)
    {
        var course = await _db.Courses
            .Include(c => c.Lessons.OrderBy(l => l.OrderIndex))
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course == null) return NotFound();

        var completedLessonIds = await _db.UserLessonProgresses
            .Where(p => p.UserId == UserId && p.LessonId != 0)
            .Select(p => new { p.LessonId, p.Score, p.CompletedAt })
            .ToListAsync();

        var completedMap = completedLessonIds.ToDictionary(p => p.LessonId, p => (p.Score, p.CompletedAt));

        var lessonDtos = course.Lessons.Select(l =>
        {
            var completed = completedMap.TryGetValue(l.Id, out var data);
            return new LessonProgressDto(
                l.Id, l.Title, l.Type.ToString(),
                completed, completed ? data.Score : 0,
                completed ? (DateTime?)data.CompletedAt : null
            );
        }).ToList();

        var totalLessons = course.Lessons.Count;
        var completedCount = lessonDtos.Count(l => l.IsCompleted);
        var progressPercent = totalLessons > 0 ? Math.Round((double)completedCount / totalLessons * 100, 1) : 0;

        return new CourseProgressDto(
            course.Id, course.Title, totalLessons, completedCount,
            progressPercent, lessonDtos
        );
    }

    [HttpPost("complete-lesson")]
    public async Task<IActionResult> CompleteLesson([FromBody] CompleteLessonRequest request)
    {
        var lesson = await _db.Lessons.FindAsync(request.LessonId);
        if (lesson == null) return NotFound(new { error = "Lesson not found" });

        var exists = await _db.UserLessonProgresses
            .AnyAsync(p => p.UserId == UserId && p.LessonId == request.LessonId);

        if (exists)
        {
            return Ok(new { message = "Already completed" });
        }

        _db.UserLessonProgresses.Add(new Models.UserLessonProgress
        {
            UserId = UserId,
            LessonId = request.LessonId,
            IsCompleted = true,
            Score = request.Score
        });

        var enrollment = await _db.UserCourseEnrollments
            .FirstOrDefaultAsync(e => e.UserId == UserId && e.CourseId == lesson.CourseId);

        if (enrollment != null)
        {
            enrollment.CompletedLessons++;

            var totalLessons = await _db.Lessons.CountAsync(l => l.CourseId == lesson.CourseId);
            if (enrollment.CompletedLessons >= totalLessons)
            {
                enrollment.IsCompleted = true;
            }
        }

        await _db.SaveChangesAsync();
        return Ok(new { message = "Lesson completed", score = request.Score });
    }

    [HttpGet("word-progress/{lessonId}")]
    public async Task<List<WordReviewResultDto>> GetWordProgress(int lessonId)
    {
        return await _db.UserWordProgresses
            .Include(p => p.WordCard)
            .Where(p => p.UserId == UserId && p.WordCard.LessonId == lessonId)
            .Select(p => new WordReviewResultDto(
                p.WordCardId, p.WordCard.Word, p.SRSLevel, p.NextReviewAt
            ))
            .ToListAsync();
    }

    [HttpPost("review-word")]
    public async Task<ActionResult<WordReviewResultDto>> ReviewWord([FromBody] ReviewWordRequest request)
    {
        var result = await _progress.ReviewWordAsync(UserId, request.WordCardId, request.IsCorrect);

        return new WordReviewResultDto(
            result.WordCardId, result.WordCard?.Word ?? "", result.SRSLevel, result.NextReviewAt
        );
    }

    [HttpGet("words-to-review")]
    public async Task<object> GetWordsToReview()
    {
        var enrolledCourseIds = await _db.UserCourseEnrollments
            .Where(e => e.UserId == UserId)
            .Select(e => e.CourseId)
            .ToListAsync();

        var existingWordIds = await _db.UserWordProgresses
            .Where(p => p.UserId == UserId)
            .Select(p => p.WordCardId)
            .ToListAsync();

        var unseededWords = await _db.WordCards
            .Where(w => enrolledCourseIds.Contains(w.Lesson.CourseId) && !existingWordIds.Contains(w.Id))
            .Include(w => w.Lesson)
            .Take(20)
            .Select(w => new
            {
                WordCardId = w.Id,
                w.Word,
                w.Translation,
                w.ExampleSentence,
                w.ExampleTranslation,
                SRSLevel = 0,
                w.LessonId,
                LessonTitle = w.Lesson.Title
            })
            .ToListAsync();

        if (unseededWords.Any())
        {
            var now = DateTime.UtcNow;
            foreach (var w in unseededWords)
            {
                _db.UserWordProgresses.Add(new Models.UserWordProgress
                {
                    UserId = UserId,
                    WordCardId = w.WordCardId,
                    CorrectCount = 0,
                    IncorrectCount = 0,
                    SRSLevel = 0,
                    NextReviewAt = now,
                    LastReviewedAt = now
                });
            }
            await _db.SaveChangesAsync();
        }

        var words = await _db.UserWordProgresses
            .Include(p => p.WordCard)
                .ThenInclude(w => w.Lesson)
            .Where(p => p.UserId == UserId && p.NextReviewAt <= DateTime.UtcNow)
            .OrderBy(p => p.NextReviewAt)
            .Take(20)
            .Select(p => new
            {
                p.WordCardId,
                p.WordCard.Word,
                p.WordCard.Translation,
                p.WordCard.ExampleSentence,
                p.WordCard.ExampleTranslation,
                p.SRSLevel,
                p.WordCard.LessonId,
                LessonTitle = p.WordCard.Lesson.Title
            })
            .ToListAsync();

        return new { words, count = words.Count };
    }

    [HttpGet("stats-detailed")]
    public async Task<StatsDetailedDto> GetDetailedStats()
    {
        var lessonProgresses = await _db.UserLessonProgresses
            .Include(p => p.Lesson)
                .ThenInclude(l => l.Course)
            .Where(p => p.UserId == UserId)
            .ToListAsync();

        var wordProgresses = await _db.UserWordProgresses
            .Where(p => p.UserId == UserId)
            .ToListAsync();

        var enrollments = await _db.UserCourseEnrollments
            .Include(e => e.Course)
                .ThenInclude(c => c.Lessons)
            .Where(e => e.UserId == UserId)
            .ToListAsync();

        var totalXP = lessonProgresses.Sum(p => p.Score);
        var streak = CalculateStreak(lessonProgresses);

        var courseStats = enrollments.Select(e => new CourseStatsDto(
            e.CourseId,
            e.Course.Title,
            e.Course.Lessons.Count,
            e.CompletedLessons,
            e.Course.Lessons.Count > 0 ? Math.Round((double)e.CompletedLessons / e.Course.Lessons.Count * 100, 1) : 0,
            lessonProgresses.Where(p => p.Lesson.CourseId == e.CourseId).Average(p => (double?)p.Score) ?? 0
        )).ToList();

        var today = DateTime.UtcNow.Date;
        var activityByDay = Enumerable.Range(0, 30).Select(i => today.AddDays(-29 + i)).Select(date =>
        {
            var dayLessons = lessonProgresses.Where(p => p.CompletedAt.Date == date).ToList();
            var dayWords = wordProgresses.Where(p => p.LastReviewedAt.Date == date).ToList();
            return new ActivityDayDto(
                date.ToString("yyyy-MM-dd"),
                dayLessons.Count,
                dayWords.Count,
                dayLessons.Sum(p => p.Score)
            );
        }).ToList();

        var lessonTypeStats = lessonProgresses
            .GroupBy(p => p.Lesson.Type.ToString())
            .Select(g => new LessonTypeStatsDto(
                g.Key,
                g.Count(),
                g.Average(p => (double)p.Score)
            )).ToList();

        var recentActivity = lessonProgresses
            .OrderByDescending(p => p.CompletedAt)
            .Take(15)
            .Select(p => new RecentActivityDto(
                p.Lesson.Type.ToString(),
                p.Lesson.Title,
                p.Score,
                p.CompletedAt
            )).ToList();

        var totalWordsReviewed = wordProgresses.Sum(p => p.CorrectCount + p.IncorrectCount);
        var coursesCompleted = enrollments.Count(e => e.IsCompleted);

        return new StatsDetailedDto(
            lessonProgresses.Count(p => p.IsCompleted),
            wordProgresses.Count,
            totalWordsReviewed,
            streak,
            totalXP,
            coursesCompleted,
            courseStats,
            activityByDay,
            lessonTypeStats,
            recentActivity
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
            if (date == expectedDate) { streak++; expectedDate = expectedDate.AddDays(-1); }
            else if (date < expectedDate) break;
        }
        return streak;
    }
}
