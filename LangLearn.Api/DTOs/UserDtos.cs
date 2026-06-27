using LangLearn.Api.Models;

namespace LangLearn.Api.DTOs;

public record EnrollRequest(int CourseId);
public record EnrollmentDto(int Id, int CourseId, string CourseTitle, DateTime EnrolledAt, bool IsCompleted, int CompletedLessons, int TotalLessons);
public record CompleteLessonRequest(int LessonId, int Score);
public record LessonProgressDto(int LessonId, string LessonTitle, string LessonType, bool IsCompleted, int Score, DateTime? CompletedAt);
public record CourseProgressDto(int CourseId, string CourseTitle, int TotalLessons, int CompletedLessons, double ProgressPercent, List<LessonProgressDto> Lessons);
public record ReviewWordRequest(int WordCardId, bool IsCorrect);
public record WordReviewResultDto(int WordCardId, string Word, int SRSLevel, DateTime? NextReviewAt);
public record DashboardDto(int TotalCoursesEnrolled, int TotalLessonsCompleted, int TotalWordsLearned, int TotalWordsToReview, List<EnrollmentDto> RecentEnrollments);
public record UserStatsDto(int TotalLessonsCompleted, int TotalWordsLearned, int CurrentStreak, int TotalXP);

public record StatsDetailedDto(
    int TotalLessonsCompleted,
    int TotalWordsLearned,
    int TotalWordsReviewed,
    int CurrentStreak,
    int TotalXP,
    int TotalCoursesCompleted,
    List<CourseStatsDto> CourseStats,
    List<ActivityDayDto> ActivityByDay,
    List<LessonTypeStatsDto> LessonTypeStats,
    List<RecentActivityDto> RecentActivity
);

public record CourseStatsDto(int CourseId, string CourseTitle, int TotalLessons, int CompletedLessons, double ProgressPercent, double AverageScore);
public record ActivityDayDto(string Date, int LessonsCompleted, int WordsReviewed, int XP);
public record LessonTypeStatsDto(string Type, int Count, double AverageScore);
public record RecentActivityDto(string Type, string Title, int Score, DateTime CompletedAt);
