using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using PharmaLink.API.Exceptions;
using PharmaLink.Application;
using PharmaLink.Application.Interfaces;
using PharmaLink.Infrastructure;
using PharmaLink.Infrastructure.Data;
using PharmaLink.Infrastructure.Persistence;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var jwt = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwt["Secret"]!);

builder.Services.AddSwaggerGen(options =>
{
  options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
  {
    Title = "PharmaLink API",
    Version = "v1"
  });

  options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
  {
    Scheme = "bearer",
    Type = SecuritySchemeType.Http,
    In = ParameterLocation.Header,
    Name = "Authorization",
    Description = "ENTER_YOUR_TOKEN_HERE",
    BearerFormat = "JWT",
  });

  options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
  {
    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
  });

});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddRateLimiter(o =>
{
  o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
  o.OnRejected = (ctx, ct) =>
  {
    ctx.HttpContext.Response.Headers.RetryAfter = "10";
    return ValueTask.CompletedTask;
  };

  o.AddFixedWindowLimiter("auth", options =>
  {
    options.Window = TimeSpan.FromMinutes(1);
    options.PermitLimit = 5;
    options.QueueLimit = 0;
  });
});

builder.Services.AddAuthentication(o =>
{
  o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
  o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
  o.TokenValidationParameters = new TokenValidationParameters()
  {
    ValidateIssuer = true,
    ValidateAudience = true,
    ValidIssuer = jwt["Issuer"],
    ValidAudience = jwt["Audience"],
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = new SymmetricSecurityKey(key)
  };
});

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
  await using (var scope = app.Services.CreateAsyncScope())
  {
    var dbContext = scope.ServiceProvider.GetRequiredService<PharmaLinkDb>();
    var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
    await DatabaseSeeder.SeedAsync(dbContext, passwordHasher, builder.Configuration);
  }

  app.UseSwagger();
  app.UseSwaggerUI(o =>
  {
    o.SwaggerEndpoint("/swagger/v1/swagger.json", "PharmaLink API v1");
  });
}

app.UseRateLimiter();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
