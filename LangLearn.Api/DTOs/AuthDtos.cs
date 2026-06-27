namespace LangLearn.Api.DTOs;

public record RegisterRequest(string Username, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(int UserId, string AccessToken, string RefreshToken, string Username, string Email, bool IsAdmin);
public record RefreshRequest(string RefreshToken);
public record UserDto(int Id, string Username, string Email, string? AvatarUrl, string? CoverUrl, bool IsAdmin, DateTime CreatedAt);
public record UpdateProfileRequest(string? Username, string? Email, string? AvatarUrl, string? CoverUrl);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
