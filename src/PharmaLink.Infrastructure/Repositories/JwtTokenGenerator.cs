using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PharmaLink.Application.Interfaces;
using PharmaLink.Domain.Entities;

namespace PharmaLink.Infrastructure.Repositories;

public sealed class JwtTokenGenerator : IJwtTokenGenerator
{
  private readonly IConfiguration _configuration;

  public JwtTokenGenerator(IConfiguration configuration)
  {
    _configuration = configuration;
  }

  public (string token, DateTime expiry) GenerateToken(User user)
  {
    var jwt = _configuration.GetSection("Jwt");

    var claims = new List<Claim>()
        {

            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("FullName", user.FullName),
            new Claim("BranchId",user.BranchId.ToString()!)
        };

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Secret"]!));

    var creds = new SigningCredentials(key, algorithm: SecurityAlgorithms.HmacSha256);

    var expiry = DateTime.UtcNow.AddMinutes(double.Parse(jwt["AccessTokenExpiryInMinutes"]!));

    var token = new JwtSecurityToken(
        issuer: jwt["Issuer"],
        audience: jwt["Audience"],
        claims,
        signingCredentials: creds,
        expires: expiry
    );

    return (new JwtSecurityTokenHandler().WriteToken(token), expiry);
  }
}
