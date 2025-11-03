using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.DTOs.Requests;
using TodoApp.Application.Interfaces;

namespace TodoApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (request == null)
                return BadRequest("Request body is required");

            if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Username and password are required");

            try
            {
                var result = await _authService.ValidateUserAndGenerateTokenAsync(request.UserName.Trim(), request.Password);
                if (result == null)
                    return Unauthorized();

                return Ok(result);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error during login for user {User}", request.UserName);
                return StatusCode(500, "An error occurred while processing the request");
            }
        }
    }
}