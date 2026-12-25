using System.ComponentModel.DataAnnotations;

namespace Authentication.DTOs;

/// <summary>Request data for creating an email and password account.</summary>
public sealed record RegisterRequest
{
    [Required, MaxLength(100)]
    public required string FirstName { get; init; }

    [Required, MaxLength(100)]
    public required string LastName { get; init; }

    [Required, EmailAddress, MaxLength(255)]
    public required string Email { get; init; }

    [Required, MinLength(8), MaxLength(128)]
    public required string Password { get; init; }
}

/// <summary>Credentials for an existing email and password account.</summary>
public sealed record LoginRequest
{
    [Required, EmailAddress, MaxLength(255)]
    public required string Email { get; init; }

    [Required, MaxLength(128)]
    public required string Password { get; init; }
}

/// <summary>Refresh token to exchange for a new access and refresh token pair.</summary>
public sealed record RefreshRequest
{
    [Required, MaxLength(512)]
    public required string RefreshToken { get; init; }
}

/// <summary>Refresh token to revoke when logging out.</summary>
public sealed record LogoutRequest
{
    [Required, MaxLength(512)]
    public required string RefreshToken { get; init; }
}

/// <summary>Public user information returned by authentication endpoints.</summary>
public sealed record UserResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    DateTimeOffset CreatedAt);

/// <summary>Access and refresh credentials issued after successful authentication.</summary>
public sealed record AuthTokenResponse(
    string AccessToken,
    string RefreshToken,
    string TokenType,
    int ExpiresIn,
    UserResponse User);