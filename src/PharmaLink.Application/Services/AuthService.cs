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
  private readonly IUserRepository _UserRepository;

  public AuthService(IPasswordHasher hasher, IJwtTokenGenerator jwtTokenGenerator, IUnitOfWork uow, IUserRepository UserRepository)
  {
    _hasher = hasher;
    _jwtTokenGenerator = jwtTokenGenerator;
    _uow = uow;
    _UserRepository = UserRepository;
  }

  public async Task<AuthResponse> LoginAsync(LoginDto dto, CancellationToken ct = default)
  {
    var user = await _UserRepository.GetByUserNameAsync(dto.UserName, ct) ??
        throw new UnauthorizedException("Invalid UserName or Password.");

    if (!user.IsActive)
      throw new ForbiddenException("Account is deleted or deactivated.");

    var valid = _hasher.Verify(dto.Password, user.PasswordHash);

    if (!valid)
      throw new UnauthorizedException("Invalid UserName or Password.");

    var (token, expiry) = _jwtTokenGenerator.GenerateToken(user);

    return new AuthResponse(user.Id.ToString(), user.UserName, user.Role.ToString(), token, expiry);
  }

  public async Task<AuthResponse> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
  {
    var user = await _UserRepository.GetByUserNameAsync(dto.UserName, ct);

    if (user != null) throw new ConflictException("User name isn't available");

    var newUser = new User()
    {
      FullName = dto.FullName,
      PasswordHash = _hasher.Hash(dto.Password),
      IsActive = true,
      UserName = dto.UserName,
      Role = UserRole.Customer
    };

    await _UserRepository.AddAsync(newUser, ct);

    await _uow.SaveChangesAsync(ct);

    var (token, expiry) = _jwtTokenGenerator.GenerateToken(newUser);

    return new AuthResponse(newUser.Id.ToString(), newUser.UserName, newUser.Role.ToString(), token, expiry);
  }
}
