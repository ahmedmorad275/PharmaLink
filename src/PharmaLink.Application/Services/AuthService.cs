using PharmaLink.Application.DTOs.Auth;
using PharmaLink.Application.Interfaces;
using PharmaLink.Domain.Exceptions;

namespace PharmaLink.Application.Services;

public class AuthService : IAuthService
{
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IUserRepositry _userRepositry;

    public AuthService(IPasswordHasher hasher, IJwtTokenGenerator jwtTokenGenerator, IUserRepositry userRepositry)
    {
        _hasher = hasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _userRepositry = userRepositry;
    }

    public async Task<AuthResponse> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var user = await _userRepositry.GetByUserNameAsync(dto.UserName, ct) ?? throw new BadRequestException("Invalid UserName or Password");

        


    }

    public Task<AuthResponse> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}
