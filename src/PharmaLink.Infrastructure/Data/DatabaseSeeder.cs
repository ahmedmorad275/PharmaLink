using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PharmaLink.Application.Interfaces;
using PharmaLink.Domain.Entities;
using PharmaLink.Domain.Enums;
using PharmaLink.Domain.Exceptions;
using PharmaLink.Infrastructure.Persistence;

namespace PharmaLink.Infrastructure.Data;

public static class DatabaseSeeder
{
  public static async Task SeedAsync(PharmaLinkDb db, IPasswordHasher hasher, IConfiguration configuration)
  {
    var adminUsername = configuration["AdminSeed:UserName"];

    var existAdmin = await db.Users.FirstOrDefaultAsync(u => u.UserName == adminUsername);

    if (existAdmin is not null)
    {
      if (existAdmin.Role != UserRole.Admin)
      {
        throw new ConflictException($"UserName:{adminUsername} belongs to a non-admin user.");
      }
      return;
    }
    var adminPassword = configuration["AdminSeed:Password"];

    if (string.IsNullOrEmpty(adminPassword))
    {
      throw new BadRequestException("Admin password must be set.");
    }

    var admin = new User()
    {
      FullName = configuration["AdminSeed:FullName"] ?? "System Administrator",
      IsActive = true,
      Role = UserRole.Admin,
      UserName = adminUsername ?? "admin",
      PasswordHash = hasher.Hash(adminPassword)
    };

    await db.Users.AddAsync(admin);

    await db.SaveChangesAsync();
  }
}
