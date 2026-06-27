using LangLearn.Api.Data;
using LangLearn.Api.DTOs;
using LangLearn.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LangLearn.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LanguagesController : ControllerBase
{
    private readonly AppDbContext _db;

    public LanguagesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<List<LanguageDto>> GetAll()
    {
        return await _db.Languages
            .Select(l => new LanguageDto(l.Id, l.Name, l.Code, l.FlagEmoji))
            .ToListAsync();
    }
}
