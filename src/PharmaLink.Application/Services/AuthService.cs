using PharmaLink.Application.DTOs.Auth;
using PharmaLink.Application.Interfaces;
using PharmaLink.Domain.Entities;
using PharmaLink.Domain.Enums;
using PharmaLink.Domain.Exceptions;

namespace PharmaLink.Application.Services;

public class AuthService : IAuthService
{
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IUnitOfWork _uow;
    private readonly IUserRepositry _userRepositry;

    public AuthService(IPasswordHasher hasher, IJwtTokenGenerator jwtTokenGenerator, IUnitOfWork uow, IUserRepositry userRepositry)
    {
        _hasher = hasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _uow = uow;
        _userRepositry = userRepositry;
    }

    public async Task<AuthResponse> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var user = await _userRepositry.GetByUserNameAsync(dto.UserName, ct) ??
            throw new BadRequestException("Invalid UserName or Password");

        var valid = _hasher.Verify(dto.Password, user.PasswordHash);

        if (!valid) throw new BadRequestException("Invalid UserName or Password");

        var (token, expiry) = _jwtTokenGenerator.GenerateToken(user);

        return new AuthResponse(user.Id.ToString(), user.UserName, user.Role.ToString(), token, expiry);
    }

    public async Task<AuthResponse> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
    {
        var user = await _userRepositry.GetByUserNameAsync(dto.UserName);

        if (user != null) throw new ConflictException("User name isn't available");

        var newUser = new User()
        {
            FullName = dto.FullName,
            PasswordHash = _hasher.Hash(dto.Password),
            IsActive = true,
            UserName = dto.UserName,
            Role = UserRole.Customer
        };

        await _userRepositry.AddAsync(newUser, ct);

        await _uow.SaveChangesAsync();

        var userFromDb = await _userRepositry.GetByUserNameAsync(dto.UserName) ?? throw new NotFoundException("User not found");

        var (token, expiry) = _jwtTokenGenerator.GenerateToken(userFromDb);

        return new AuthResponse(userFromDb.Id.ToString(), userFromDb.UserName, userFromDb.Role.ToString(), token, expiry);
    }
}
