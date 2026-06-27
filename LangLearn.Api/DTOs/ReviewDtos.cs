using LangLearn.Api.Models;

namespace LangLearn.Api.DTOs;

public record ReviewStatsDto(int TotalCorrect, int TotalIncorrect, int CurrentStreak);
