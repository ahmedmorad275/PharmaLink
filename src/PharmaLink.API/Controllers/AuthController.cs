using Microsoft.AspNetCore.Mvc;
using PharmaLink.Application.DTOs.Auth;
using PharmaLink.Application.Interfaces;

namespace PharmaLink.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginDto dto, CancellationToken ct = default)
        {
            return Ok(await _authService.LoginAsync(dto, ct));
        }



        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto, CancellationToken ct = default)
        {
            var response = await _authService.RegisterAsync(dto, ct);
            return Created("", response);
        }
    }
}