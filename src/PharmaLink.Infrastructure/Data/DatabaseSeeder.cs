using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PharmaLink.Application.Interfaces;
using PharmaLink.Domain.Entities;
using PharmaLink.Domain.Enums;
using PharmaLink.Infrastructure.Persistence;

namespace PharmaLink.Infrastructure.Data;

public static class DatabaseSeeder
{
  public static async Task SeedAsync(PharmaLinkDb db, IPasswordHasher hasher)
  {
    var users = await db.Set<User>().ToListAsync();

    if (users.Any()) return;

    var adminUsername = "pharmaLink27";

    var adminPassword = "admin123";

    var admin = new User()
    {
      FullName = "Admin",
      IsActive = true,
      Role = UserRole.Admin,
      UserName = adminUsername,
      PasswordHash = hasher.Hash(adminPassword)
    };

    await db.Users.AddAsync(admin);

    await db.SaveChangesAsync();
  }
}
