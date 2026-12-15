using Microsoft.Extensions.DependencyInjection;
using PharmaLink.Application.Interfaces;
using PharmaLink.Application.Services;
using FluentValidation;
using PharmaLink.Application.Validators.Users;
namespace PharmaLink.Application;

public static class DependencyInjection
{
  public static IServiceCollection AddApplication(this IServiceCollection services)
  {
    services.AddScoped<IAuthService, AuthService>();
    services.AddScoped<IDrugService, DrugService>();
    services.AddValidatorsFromAssemblyContaining<UserLoginValidator>();
    return services;
  }
}
