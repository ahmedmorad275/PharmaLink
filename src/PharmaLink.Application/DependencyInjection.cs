using Microsoft.Extensions.DependencyInjection;
using PharmaLink.Application.Interfaces;
using PharmaLink.Application.Services;

namespace PharmaLink.Application;

public static class DependencyInjection
{
  public static IServiceCollection AddApplication(this IServiceCollection services)
  {
    services.AddScoped<IAuthService, AuthService>();
    return services;
  }
}
