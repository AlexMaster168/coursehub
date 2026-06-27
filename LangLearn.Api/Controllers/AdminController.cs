using System.Security.Claims;
using LangLearn.Api.Data;
using LangLearn.Api.DTOs;
using LangLearn.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LangLearn.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminController(AppDbContext db)
    {
        _db = db;
    }

    private bool IsAdmin => User.FindFirstValue("IsAdmin") == "true";

    [HttpGet("stats")]
    public async Task<object> GetStats()
    {
        if (!IsAdmin) return Forbid();
        return new
        {
            TotalUsers = await _db.Users.CountAsync(),
            TotalCourses = await _db.Courses.CountAsync(),
            TotalLessons = await _db.Lessons.CountAsync(),
            TotalWords = await _db.WordCards.CountAsync(),
            TotalEnrollments = await _db.UserCourseEnrollments.CountAsync()
        };
    }

    [HttpGet("users")]
    public async Task<List<object>> GetUsers()
    {
        if (!IsAdmin) return new List<object>();
        return await _db.Users
            .Select(u => new
            {
                u.Id, u.Username, u.Email, u.IsAdmin, u.CreatedAt,
                Enrollments = u.Enrollments.Count,
                WordsLearned = u.WordProgresses.Count
            })
            .Cast<object>()
            .ToListAsync();
    }

    [HttpPut("users/{id}/toggle-admin")]
    public async Task<IActionResult> ToggleAdmin(int id)
    {
        if (!IsAdmin) return Forbid();
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        user.IsAdmin = !user.IsAdmin;
        await _db.SaveChangesAsync();
        return Ok(new { user.IsAdmin });
    }

    [HttpGet("courses")]
    public async Task<List<CourseDto>> GetCourses()
    {
        if (!IsAdmin) return new List<CourseDto>();
        var courses = await _db.Courses
            .Include(c => c.Language)
            .Include(c => c.Lessons)
            .OrderBy(c => c.OrderIndex)
            .ToListAsync();

        return courses.Select(c => new CourseDto(
            c.Id, c.Title, c.Description, c.ImageUrl,
            c.Level.ToString(), c.LanguageId, c.Language.Name,
            c.OrderIndex, c.Lessons.Count
        )).ToList();
    }

    [HttpPost("courses")]
    public async Task<ActionResult<CourseDto>> CreateCourse(CreateCourseRequest request)
    {
        if (!IsAdmin) return Forbid();
        var course = new Course
        {
            Title = request.Title,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            Level = request.Level,
            LanguageId = request.LanguageId,
            OrderIndex = request.OrderIndex
        };

        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        var lang = await _db.Languages.FindAsync(request.LanguageId);

        return CreatedAtAction(null, new CourseDto(
            course.Id, course.Title, course.Description, course.ImageUrl,
            course.Level.ToString(), course.LanguageId, lang?.Name ?? "",
            course.OrderIndex, 0));
    }

    [HttpPut("courses/{id}")]
    public async Task<IActionResult> UpdateCourse(int id, CreateCourseRequest request)
    {
        if (!IsAdmin) return Forbid();
        var course = await _db.Courses.FindAsync(id);
        if (course == null) return NotFound();

        course.Title = request.Title;
        course.Description = request.Description;
        course.ImageUrl = request.ImageUrl;
        course.Level = request.Level;
        course.LanguageId = request.LanguageId;
        course.OrderIndex = request.OrderIndex;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("courses/{id}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        if (!IsAdmin) return Forbid();
        var course = await _db.Courses.FindAsync(id);
        if (course == null) return NotFound();

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("courses/{courseId}/lessons")]
    public async Task<List<LessonSummaryDto>> GetLessons(int courseId)
    {
        if (!IsAdmin) return new List<LessonSummaryDto>();
        var lessons = await _db.Lessons
            .Where(l => l.CourseId == courseId)
            .OrderBy(l => l.OrderIndex)
            .ToListAsync();

        return lessons.Select(l => new LessonSummaryDto(
            l.Id, l.Title, l.Type.ToString(), l.DurationMinutes, l.OrderIndex
        )).ToList();
    }

    [HttpPost("courses/{courseId}/lessons")]
    public async Task<ActionResult<LessonSummaryDto>> CreateLesson(int courseId, CreateLessonRequest request)
    {
        if (!IsAdmin) return Forbid();
        var lesson = new Lesson
        {
            CourseId = courseId,
            Title = request.Title,
            Description = request.Description,
            Type = request.Type,
            VideoUrl = request.VideoUrl,
            ContentUrl = request.ContentUrl,
            DurationMinutes = request.DurationMinutes,
            OrderIndex = request.OrderIndex
        };

        _db.Lessons.Add(lesson);
        await _db.SaveChangesAsync();

        return CreatedAtAction(null, new LessonSummaryDto(
            lesson.Id, lesson.Title, lesson.Type.ToString(),
            lesson.DurationMinutes, lesson.OrderIndex));
    }

    [HttpPut("lessons/{id}")]
    public async Task<IActionResult> UpdateLesson(int id, CreateLessonRequest request)
    {
        if (!IsAdmin) return Forbid();
        var lesson = await _db.Lessons.FindAsync(id);
        if (lesson == null) return NotFound();

        lesson.Title = request.Title;
        lesson.Description = request.Description;
        lesson.Type = request.Type;
        lesson.VideoUrl = request.VideoUrl;
        lesson.ContentUrl = request.ContentUrl;
        lesson.DurationMinutes = request.DurationMinutes;
        lesson.OrderIndex = request.OrderIndex;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("lessons/{id}")]
    public async Task<IActionResult> DeleteLesson(int id)
    {
        if (!IsAdmin) return Forbid();
        var lesson = await _db.Lessons.FindAsync(id);
        if (lesson == null) return NotFound();

        _db.Lessons.Remove(lesson);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("lessons/{lessonId}/words")]
    public async Task<List<WordCardDto>> GetWords(int lessonId)
    {
        if (!IsAdmin) return new List<WordCardDto>();
        return await _db.WordCards
            .Where(w => w.LessonId == lessonId)
            .Select(w => new WordCardDto(
                w.Id, w.Word, w.Translation, w.ExampleSentence,
                w.ExampleTranslation, w.ImageUrl, w.AudioUrl, w.Phonetic, w.Distractors
            ))
            .ToListAsync();
    }

    [HttpPost("lessons/{lessonId}/words")]
    public async Task<ActionResult<WordCardDto>> CreateWord(int lessonId, CreateWordCardRequest request)
    {
        if (!IsAdmin) return Forbid();
        var card = new WordCard
        {
            LessonId = lessonId,
            Word = request.Word,
            Translation = request.Translation,
            ExampleSentence = request.ExampleSentence,
            ExampleTranslation = request.ExampleTranslation,
            ImageUrl = request.ImageUrl,
            AudioUrl = request.AudioUrl,
            Phonetic = request.Phonetic,
            Distractors = request.Distractors
        };

        _db.WordCards.Add(card);
        await _db.SaveChangesAsync();

        return CreatedAtAction(null, new WordCardDto(
            card.Id, card.Word, card.Translation, card.ExampleSentence,
            card.ExampleTranslation, card.ImageUrl, card.AudioUrl, card.Phonetic, card.Distractors));
    }

    [HttpPut("words/{id}")]
    public async Task<IActionResult> UpdateWord(int id, CreateWordCardRequest request)
    {
        if (!IsAdmin) return Forbid();
        var card = await _db.WordCards.FindAsync(id);
        if (card == null) return NotFound();

        card.Word = request.Word;
        card.Translation = request.Translation;
        card.ExampleSentence = request.ExampleSentence;
        card.ExampleTranslation = request.ExampleTranslation;
        card.ImageUrl = request.ImageUrl;
        card.AudioUrl = request.AudioUrl;
        card.Phonetic = request.Phonetic;
        card.Distractors = request.Distractors;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("words/{id}")]
    public async Task<IActionResult> DeleteWord(int id)
    {
        if (!IsAdmin) return Forbid();
        var card = await _db.WordCards.FindAsync(id);
        if (card == null) return NotFound();

        _db.WordCards.Remove(card);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("languages")]
    public async Task<List<LanguageDto>> GetLanguages()
    {
        if (!IsAdmin) return new List<LanguageDto>();
        return await _db.Languages
            .Select(l => new LanguageDto(l.Id, l.Name, l.Code, l.FlagEmoji))
            .ToListAsync();
    }

    [HttpPost("languages")]
    public async Task<ActionResult<LanguageDto>> CreateLanguage([FromBody] CreateLanguageRequest request)
    {
        if (!IsAdmin) return Forbid();
        var lang = new Language { Name = request.Name, Code = request.Code, FlagEmoji = request.FlagEmoji };
        _db.Languages.Add(lang);
        await _db.SaveChangesAsync();
        return CreatedAtAction(null, new LanguageDto(lang.Id, lang.Name, lang.Code, lang.FlagEmoji));
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadFile(IFormFile file)
    {
        if (!IsAdmin) return Forbid();
        if (file == null || file.Length == 0)
            return BadRequest(new { error = "No file uploaded" });

        var allowedTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
        if (!allowedTypes.Contains(file.ContentType))
            return BadRequest(new { error = "Only JPG, PNG, GIF, WebP files are allowed" });

        if (file.Length > 10 * 1024 * 1024)
            return BadRequest(new { error = "File size must be under 10MB" });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{ext}";
        var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        Directory.CreateDirectory(uploadsDir);

        var filePath = Path.Combine(uploadsDir, fileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return Ok(new { url = $"/uploads/{fileName}" });
    }
}

public record CreateLanguageRequest(string Name, string Code, string? FlagEmoji);
