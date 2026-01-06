using Microsoft.AspNetCore.Mvc;
using HolisticRanching.DTOs;
using HolisticRanching.Services;

namespace HolisticRanching.Controllers;

[ApiController]
[Route("v1/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request.Username, request.Password);
        
        if (result == null)
        {
            return Unauthorized(new ApiError
            {
                Error = new ErrorDetails
                {
                    Code = "invalid_credentials",
                    Message = "Invalid username or password"
                }
            });
        }

        return Ok(new LoginResponse
        {
            Token = result.Value.Token,
            ExpiresAt = result.Value.ExpiresAt
        });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var authHeader = Request.Headers["Authorization"].ToString();
        if (authHeader.StartsWith("Bearer "))
        {
            var token = authHeader.Substring("Bearer ".Length);
            await _authService.LogoutAsync(token);
        }

        return NoContent();
    }
}
