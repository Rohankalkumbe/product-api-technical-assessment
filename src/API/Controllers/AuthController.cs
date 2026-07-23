using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Application.DTOs;
using ProductApi.Application.Interfaces;

namespace ProductApi.API.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[Microsoft.AspNetCore.Mvc.ApiVersion("1.0")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly ITokenService _tokenService;
    private readonly IConfiguration _configuration;

    public AuthController(ITokenService tokenService, IConfiguration configuration)
    {
        _tokenService = tokenService;
        _configuration = configuration;
    }

    /// <summary>
    /// Demo login endpoint. Replace with real user validation (e.g. ASP.NET Identity)
    /// before using this in production.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponseDto> Login([FromBody] LoginRequestDto request)
    {
        // Demo-only credential check. Swap this for a real identity/user store.
        var demoUser = _configuration["DemoUser:Username"] ?? "admin";
        var demoPass = _configuration["DemoUser:Password"] ?? "Password123!";

        if (request.Username != demoUser || request.Password != demoPass)
        {
            return Unauthorized(new { message = "Invalid username or password." });
        }

        var tokens = _tokenService.GenerateTokens(request.Username);
        return Ok(tokens);
    }

    /// <summary>Exchange an expired access token + valid refresh token for a new token pair.</summary>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponseDto> Refresh([FromBody] RefreshRequestDto request)
    {
        try
        {
            var tokens = _tokenService.RefreshTokens(request.AccessToken, request.RefreshToken);
            return Ok(tokens);
        }
        catch
        {
            return Unauthorized(new { message = "Invalid access token or refresh token." });
        }
    }
}
