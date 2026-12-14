using FinanceMarketSimulator.BLL.DTOs;
using FinanceMarketSimulator.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FinanceMarketSimulator.API.Controllers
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

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterDto request)
        {
            IdentityResult result =
                await _authService.RegisterAsync(request);

            if (!result.Succeeded)
            {
                return BadRequest(new
                {
                    Message = "Registration failed.",
                    Errors = result.Errors.Select(
                        error => error.Description)
                });
            }

            return Ok(new
            {
                Message = "Registration successful."
            });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginDto request)
        {
            AuthResponseDto? response =
                await _authService.LoginAsync(request);

            if (response == null)
            {
                return Unauthorized(new
                {
                    Message = "Invalid login credentials."
                });
            }

            return Ok(response);
        }
    }
}