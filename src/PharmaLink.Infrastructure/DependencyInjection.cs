using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PharmaLink.Application.Interfaces;
using PharmaLink.Infrastructure.Persistence;
using PharmaLink.Infrastructure.Repositories;
using PharmaLink.Infrastructure.Services;

namespace PharmaLink.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddDbContext<PharmaLinkDb>(o =>
    {
      o.UseSqlServer(configuration.GetConnectionString("Default"));
    });

    services.AddScoped<IUnitOfWork, UnitOfWork>();
    services.AddScoped<IUserRepository, UserRepository>();
    services.AddScoped<IDrugRepository, DrugRepository>();
    services.AddSingleton<IPasswordHasher, PasswordHasher>();
    services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
    return services;
  }
}
