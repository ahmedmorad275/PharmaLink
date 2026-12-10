namespace PharmaLink.Application.DTOs.Auth;

public record RegisterDto(string FullName, string UserName, string Password);

public record LoginDto(string UserName, string Password);

public record AuthResponse(
    string Id,
    string UserName,
    string Role,
    string Token,
    DateTime ExpiresAt
);