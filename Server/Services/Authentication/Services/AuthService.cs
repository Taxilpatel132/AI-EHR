using System.Security.Cryptography;
using Authentication.DTOs;
using Authentication.Models;
using Authentication.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Authentication.Services;

public interface IAuthService
{
    Task<AuthTokenResponse?> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    Task<AuthTokenResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<AuthTokenResponse?> RefreshAsync(string refreshToken, CancellationToken cancellationToken);
    Task<AuthTokenResponse?> SignInWithGoogleAsync(GoogleIdentity identity, CancellationToken cancellationToken);
    Task LogoutAsync(Guid userId, string refreshToken, CancellationToken cancellationToken);
    Task<UserResponse?> GetUserAsync(Guid userId, CancellationToken cancellationToken);
}

public sealed class AuthService(
    IUserRepository users,
    IExternalLoginRepository externalLogins,
    IRefreshTokenRepository refreshTokens,
    IUnitOfWork unitOfWork,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokens) : IAuthService
{
    private readonly User _dummyUser = new()
    {
        Id = Guid.Empty,
        FirstName = "Invalid",
        LastName = "Login",
        Email = "invalid@example.test",
        Role = "User",
        CreatedAt = DateTime.UtcNow
    };
    private readonly string _dummyPasswordHash = passwordHasher.HashPassword(
        new User
        {
            Id = Guid.Empty,
            FirstName = "Invalid",
            LastName = "Login",
            Email = "invalid@example.test",
            Role = "User",
            CreatedAt = DateTime.UtcNow
        },
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));

    public async Task<AuthTokenResponse?> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(request.Email);
        if (await users.GetByEmailAsync(email, cancellationToken) is not null)
        {
            return null;
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            Role = "User",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        var refreshToken = tokens.GenerateRefreshToken(user.Id);
        users.Add(user);
        refreshTokens.Add(refreshToken.Entity);

        // The unique email index also handles two registrations racing past the lookup above.
        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (RepositoryConflictException)
        {
            return null;
        }

        return tokens.CreateResponse(user, refreshToken.Value);
    }

    public async Task<AuthTokenResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(request.Email);
        var user = await users.GetByEmailAsync(email, cancellationToken);
        // Verify a dummy hash for missing or passwordless users to keep failed-login work similar.
        var storedHash = user?.PasswordHash ?? _dummyPasswordHash;
        var verification = passwordHasher.VerifyHashedPassword(user ?? _dummyUser, storedHash, request.Password);
        if (user is null || !user.IsActive || verification == PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        }

        var refreshToken = tokens.GenerateRefreshToken(user.Id);
        refreshTokens.Add(refreshToken.Entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return tokens.CreateResponse(user, refreshToken.Value);
    }

    public async Task<AuthTokenResponse?> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var hash = tokens.HashRefreshToken(refreshToken);
        // This read supplies the token family; the repository reloads it inside its rotation transaction.
        var stored = await refreshTokens.GetByHashWithUserAsync(hash, cancellationToken);
        if (stored is null)
        {
            return null;
        }

        var replacement = tokens.GenerateRefreshToken(stored.UserId, stored.TokenFamilyId);
        var rotation = await refreshTokens.RotateAsync(
            hash,
            replacement.Entity,
            DateTime.UtcNow,
            cancellationToken);
        return !rotation.Succeeded || rotation.User is null
            ? null
            : tokens.CreateResponse(rotation.User, replacement.Value);
    }

    public async Task<AuthTokenResponse?> SignInWithGoogleAsync(GoogleIdentity identity, CancellationToken cancellationToken)
    {
        var providerLogin = await externalLogins.GetByProviderUserIdAsync("Google", identity.Subject, cancellationToken);

        User? user = providerLogin?.User;
        if (user is null)
        {
            var email = NormalizeEmail(identity.Email);
            user = await users.GetByEmailAsync(email, cancellationToken);
            if (user is null)
            {
                user = new User
                {
                    Id = Guid.NewGuid(),
                    FirstName = Limit(identity.GivenName, 100, email.Split('@')[0]),
                    LastName = Limit(identity.FamilyName, 100, string.Empty),
                    Email = email,
                    Role = "User",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };
                users.Add(user);
            }

            externalLogins.Add(new ExternalLogin
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Provider = "Google",
                ProviderUserId = identity.Subject,
                ProviderEmail = identity.Email,
                CreatedAt = DateTime.UtcNow
            });
        }

        if (!user.IsActive)
        {
            return null;
        }

        var refreshToken = tokens.GenerateRefreshToken(user.Id);
        refreshTokens.Add(refreshToken.Entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return tokens.CreateResponse(user, refreshToken.Value);
    }

    public async Task LogoutAsync(Guid userId, string refreshToken, CancellationToken cancellationToken)
    {
        var hash = tokens.HashRefreshToken(refreshToken);
        var stored = await refreshTokens.GetByUserAndHashAsync(
            userId,
            hash,
            cancellationToken);
        if (stored is null)
        {
            return;
        }

        await refreshTokens.RevokeFamilyAsync(userId, stored.TokenFamilyId, DateTime.UtcNow, cancellationToken);
    }

    public async Task<UserResponse?> GetUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await users.GetActiveByIdAsync(userId, cancellationToken);
        return user is null ? null : TokenService.ToResponse(user);
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static string Limit(string? value, int maxLength, string fallback)
    {
        var result = string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        return result.Length <= maxLength ? result : result[..maxLength];
    }
}