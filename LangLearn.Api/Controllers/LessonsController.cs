using System.Security.Claims;
using LangLearn.Api.Data;
using LangLearn.Api.DTOs;
using LangLearn.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LangLearn.Api.Controllers;

[ApiController]
[Route("api/courses/{courseId}/[controller]")]
public class LessonsController : ControllerBase
{
    private readonly AppDbContext _db;

    public LessonsController(AppDbContext db)
    {
        _db = db;
    }

    private bool IsAdmin => User.FindFirstValue("IsAdmin") == "true";

    [HttpGet]
    public async Task<List<LessonSummaryDto>> GetAll(int courseId)
    {
        var lessons = await _db.Lessons
            .Where(l => l.CourseId == courseId)
            .OrderBy(l => l.OrderIndex)
            .ToListAsync();

        return lessons.Select(l => new LessonSummaryDto(
            l.Id, l.Title, l.Type.ToString(), l.DurationMinutes, l.OrderIndex
        )).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LessonDetailDto>> Get(int courseId, int id)
    {
        var lesson = await _db.Lessons
            .Include(l => l.WordCards)
            .FirstOrDefaultAsync(l => l.Id == id && l.CourseId == courseId);

        if (lesson == null) return NotFound();

        return new LessonDetailDto(
            lesson.Id, lesson.Title, lesson.Description, lesson.Type.ToString(),
            lesson.VideoUrl, lesson.ContentUrl, lesson.DurationMinutes,
            lesson.OrderIndex,
            lesson.WordCards.Select(w => new WordCardDto(
                w.Id, w.Word, w.Translation, w.ExampleSentence,
                w.ExampleTranslation, w.ImageUrl, w.AudioUrl, w.Phonetic, w.Distractors
            )).ToList()
        );
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<LessonSummaryDto>> Create(int courseId, CreateLessonRequest request)
    {
        if (!IsAdmin) return Forbid();
        if (!await _db.Courses.AnyAsync(c => c.Id == courseId))
            return NotFound(new { error = "Course not found" });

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

        return CreatedAtAction(nameof(Get), new { courseId, id = lesson.Id },
            new LessonSummaryDto(lesson.Id, lesson.Title, lesson.Type.ToString(), lesson.DurationMinutes, lesson.OrderIndex));
    }

    [Authorize]
    [HttpPost("{lessonId}/words")]
    public async Task<ActionResult<WordCardDto>> AddWordCard(int courseId, int lessonId, CreateWordCardRequest request)
    {
        if (!IsAdmin) return Forbid();
        var lesson = await _db.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId && l.CourseId == courseId);
        if (lesson == null) return NotFound();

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

        return new WordCardDto(card.Id, card.Word, card.Translation,
            card.ExampleSentence, card.ExampleTranslation,
            card.ImageUrl, card.AudioUrl, card.Phonetic, card.Distractors);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int courseId, int id)
    {
        if (!IsAdmin) return Forbid();
        var lesson = await _db.Lessons.FirstOrDefaultAsync(l => l.Id == id && l.CourseId == courseId);
        if (lesson == null) return NotFound();

        _db.Lessons.Remove(lesson);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
