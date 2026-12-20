using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Authentication.DTOs;
using Authentication.Models;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.IdentityModel.Tokens;

namespace Authentication.Services;

public sealed class AuthTokenOptions
{
    public required byte[] AccessSecret { get; init; }
    public required byte[] RefreshSecret { get; init; }
    public required TimeSpan AccessLifetime { get; init; }
    public required TimeSpan RefreshLifetime { get; init; }

    public static AuthTokenOptions FromConfiguration(IConfiguration configuration)
    {
        var accessSecret = configuration["JWT_ACCESS_SECRET"];
        var refreshSecret = configuration["JWT_REFRESH_SECRET"];
        if (string.IsNullOrWhiteSpace(accessSecret) || Encoding.UTF8.GetByteCount(accessSecret) < 32)
        {
            throw new InvalidOperationException("JWT_ACCESS_SECRET must contain at least 32 bytes.");
        }

        if (string.IsNullOrWhiteSpace(refreshSecret) || Encoding.UTF8.GetByteCount(refreshSecret) < 32)
        {
            throw new InvalidOperationException("JWT_REFRESH_SECRET must contain at least 32 bytes.");
        }

        return new AuthTokenOptions
        {
            AccessSecret = Encoding.UTF8.GetBytes(accessSecret),
            RefreshSecret = Encoding.UTF8.GetBytes(refreshSecret),
            AccessLifetime = ParseLifetime(configuration["JWT_ACCESS_EXPIRES_IN"] ?? "15m"),
            RefreshLifetime = ParseLifetime(configuration["JWT_REFRESH_EXPIRES_IN"] ?? "7d")
        };
    }

    private static TimeSpan ParseLifetime(string value)
    {
        if (value.Length < 2 || !int.TryParse(value[..^1], NumberStyles.None, CultureInfo.InvariantCulture, out var amount) || amount <= 0)
        {
            throw new InvalidOperationException("Token expiry must use a positive duration such as 15m or 7d.");
        }

        return char.ToLowerInvariant(value[^1]) switch
        {
            's' => TimeSpan.FromSeconds(amount),
            'm' => TimeSpan.FromMinutes(amount),
            'h' => TimeSpan.FromHours(amount),
            'd' => TimeSpan.FromDays(amount),
            _ => throw new InvalidOperationException("Token expiry must use s, m, h, or d units.")
        };
    }
}

public sealed record GeneratedRefreshToken(string Value, RefreshToken Entity);

public interface ITokenService
{
    AuthTokenResponse CreateResponse(User user, string refreshToken);
    GeneratedRefreshToken GenerateRefreshToken(Guid userId, Guid? familyId = null);
    string HashRefreshToken(string refreshToken);
}

public sealed class TokenService(AuthTokenOptions options) : ITokenService
{
    public const string Issuer = "AI-EHR.Authentication";
    public const string Audience = "AI-EHR.Client";

    public AuthTokenResponse CreateResponse(User user, string refreshToken)
    {
        var now = DateTime.UtcNow;
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("role", user.Role),
            new Claim("first_name", user.FirstName),
            new Claim("last_name", user.LastName)
        };
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(options.AccessSecret),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            Issuer,
            Audience,
            claims,
            now,
            now.Add(options.AccessLifetime),
            credentials);

        return new AuthTokenResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            refreshToken,
            "Bearer",
            checked((int)options.AccessLifetime.TotalSeconds),
            ToResponse(user));
    }

    public GeneratedRefreshToken GenerateRefreshToken(Guid userId, Guid? familyId = null)
    {
        var value = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(64));
        var now = DateTime.UtcNow;
        return new GeneratedRefreshToken(value, new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = HashRefreshToken(value),
            TokenFamilyId = familyId ?? Guid.NewGuid(),
            CreatedAt = now,
            ExpiresAt = now.Add(options.RefreshLifetime)
        });
    }

    // Store only a keyed hash so a database leak does not expose usable refresh tokens.
    public string HashRefreshToken(string refreshToken) => Convert.ToHexString(
        HMACSHA256.HashData(options.RefreshSecret, Encoding.UTF8.GetBytes(refreshToken)));

    public static UserResponse ToResponse(User user) => new(
        user.Id,
        user.FirstName,
        user.LastName,
        user.Email,
        user.Role,
        new DateTimeOffset(DateTime.SpecifyKind(user.CreatedAt, DateTimeKind.Utc)));
}