using Barber.Application.Abstractions;
using Barber.Application.DTOs.AuthDto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Barber.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]

        public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
        {
            // Servise git ve giriş yapmaya çalış
            var result = await _authService.LoginAsync(dto);
            if (result == null)
            {
                return Unauthorized(new { Message = "Invalid email or password." });
            }
            return Ok(result);
        }
    }
}
