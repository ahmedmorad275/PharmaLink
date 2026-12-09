using PharmaLink.Application.DTOs.Auth;

namespace PharmaLink.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterDto dto, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginDto dto, CancellationToken ct = default);
}
