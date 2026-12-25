using System.Security.Claims;
using Authentication.DTOs;
using Authentication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Authentication.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService, IGoogleOAuthService googleOAuth) : ControllerBase
{
    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    [ProducesResponseType<AuthTokenResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var response = await authService.RegisterAsync(request, cancellationToken);
        return response is null
            ? Conflict(new ProblemDetails { Title = "An account with this email already exists.", Status = StatusCodes.Status409Conflict })
            : Created("/api/auth/me", response);
    }

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    [ProducesResponseType<AuthTokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var response = await authService.LoginAsync(request, cancellationToken);
        return response is null
            ? Unauthorized(new ProblemDetails { Title = "Email or password is incorrect.", Status = StatusCodes.Status401Unauthorized })
            : Ok(response);
    }

    [HttpGet("google/login")]
    [EnableRateLimiting("auth")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GoogleLogin()
    {
        try
        {
            return Redirect(googleOAuth.CreateAuthorizationUrl(HttpContext));
        }
        catch (GoogleOAuthException exception)
        {
            return Problem(statusCode: exception.StatusCode, title: "Google sign-in is unavailable.");
        }
    }

    [HttpGet("google/callback")]
    [EnableRateLimiting("auth")]
    [ProducesResponseType<AuthTokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GoogleCallback(
        [FromQuery] string? code,
        [FromQuery] string? state,
        [FromQuery] string? error,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(error))
        {
            return BadRequest(new ProblemDetails { Title = "Google sign-in was cancelled.", Status = StatusCodes.Status400BadRequest });
        }

        try
        {
            var identity = await googleOAuth.CompleteAsync(HttpContext, code, state, cancellationToken);
            var response = await authService.SignInWithGoogleAsync(identity, cancellationToken);
            return response is null
                ? Conflict(new ProblemDetails { Title = "Google sign-in is not linked to this account.", Status = StatusCodes.Status409Conflict })
                : Ok(response);
        }
        catch (GoogleOAuthException exception)
        {
            return Problem(statusCode: exception.StatusCode, title: "Google sign-in could not be completed.");
        }
    }

    [HttpPost("refresh")]
    [EnableRateLimiting("auth")]
    [ProducesResponseType<AuthTokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(RefreshRequest request, CancellationToken cancellationToken)
    {
        var response = await authService.RefreshAsync(request.RefreshToken, cancellationToken);
        return response is null
            ? Unauthorized(new ProblemDetails { Title = "Refresh token is invalid or expired.", Status = StatusCodes.Status401Unauthorized })
            : Ok(response);
    }

    [Authorize]
    [HttpPost("logout")]
    [EnableRateLimiting("auth")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(LogoutRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        await authService.LogoutAsync(userId, request.RefreshToken, cancellationToken);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var user = await authService.GetUserAsync(userId, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    private bool TryGetUserId(out Guid userId) =>
        Guid.TryParse(User.FindFirstValue("sub"), out userId);
}