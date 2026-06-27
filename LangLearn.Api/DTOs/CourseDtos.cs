using LangLearn.Api.Models;

namespace LangLearn.Api.DTOs;

public record LanguageDto(int Id, string Name, string Code, string? FlagEmoji);
public record CourseDto(int Id, string Title, string? Description, string? ImageUrl, string Level, int LanguageId, string LanguageName, int OrderIndex, int LessonCount);
public record CourseDetailDto(int Id, string Title, string? Description, string? ImageUrl, string Level, int LanguageId, string LanguageName, int OrderIndex, List<LessonSummaryDto> Lessons);
public record LessonSummaryDto(int Id, string Title, string Type, int DurationMinutes, int OrderIndex);
public record LessonDetailDto(int Id, string Title, string? Description, string Type, string? VideoUrl, string? ContentUrl, int DurationMinutes, int OrderIndex, List<WordCardDto> WordCards);
public record WordCardDto(int Id, string Word, string Translation, string? ExampleSentence, string? ExampleTranslation, string? ImageUrl, string? AudioUrl, string? Phonetic, string? Distractors);
public record CreateCourseRequest(string Title, string? Description, string? ImageUrl, ProficiencyLevel Level, int LanguageId, int OrderIndex);
public record CreateLessonRequest(string Title, string? Description, LessonType Type, string? VideoUrl, string? ContentUrl, int DurationMinutes, int OrderIndex);
public record CreateWordCardRequest(string Word, string Translation, string? ExampleSentence, string? ExampleTranslation, string? ImageUrl, string? AudioUrl, string? Phonetic, string? Distractors);
