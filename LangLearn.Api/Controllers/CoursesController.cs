using System.Security.Claims;
using LangLearn.Api.Data;
using LangLearn.Api.DTOs;
using LangLearn.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LangLearn.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CoursesController(AppDbContext db)
    {
        _db = db;
    }

    private bool IsAdmin => User.FindFirstValue("IsAdmin") == "true";

    [HttpGet]
    public async Task<List<CourseDto>> GetAll([FromQuery] int? languageId, [FromQuery] string? level)
    {
        var query = _db.Courses
            .Include(c => c.Language)
            .Include(c => c.Lessons)
            .AsQueryable();

        if (languageId.HasValue)
            query = query.Where(c => c.LanguageId == languageId);

        if (!string.IsNullOrEmpty(level) && Enum.TryParse<ProficiencyLevel>(level, true, out var lvl))
            query = query.Where(c => c.Level == lvl);

        var courses = await query.OrderBy(c => c.OrderIndex).ToListAsync();

        return courses.Select(c => new CourseDto(
            c.Id, c.Title, c.Description, c.ImageUrl,
            c.Level.ToString(), c.LanguageId, c.Language.Name,
            c.OrderIndex, c.Lessons.Count
        )).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CourseDetailDto>> Get(int id)
    {
        var course = await _db.Courses
            .Include(c => c.Language)
            .Include(c => c.Lessons.OrderBy(l => l.OrderIndex))
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null) return NotFound();

        return new CourseDetailDto(
            course.Id, course.Title, course.Description, course.ImageUrl,
            course.Level.ToString(), course.LanguageId, course.Language.Name,
            course.OrderIndex,
            course.Lessons.Select(l => new LessonSummaryDto(
                l.Id, l.Title, l.Type.ToString(), l.DurationMinutes, l.OrderIndex
            )).ToList()
        );
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<CourseDto>> Create(CreateCourseRequest request)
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

        return CreatedAtAction(nameof(Get), new { id = course.Id },
            new CourseDto(course.Id, course.Title, course.Description, course.ImageUrl,
                course.Level.ToString(), course.LanguageId, lang?.Name ?? "", course.OrderIndex, 0));
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateCourseRequest request)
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

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!IsAdmin) return Forbid();
        var course = await _db.Courses.FindAsync(id);
        if (course == null) return NotFound();

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
