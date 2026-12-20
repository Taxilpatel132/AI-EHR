using Authentication.Models;

namespace Authentication.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByHashWithUserAsync(string tokenHash, CancellationToken cancellationToken);
    Task<RefreshToken?> GetByUserAndHashAsync(Guid userId, string tokenHash, CancellationToken cancellationToken);
    Task<RefreshTokenRotationResult> RotateAsync(
        string tokenHash,
        RefreshToken replacement,
        DateTime now,
        CancellationToken cancellationToken);
    Task RevokeFamilyAsync(Guid userId, Guid familyId, DateTime revokedAt, CancellationToken cancellationToken);
    void Add(RefreshToken refreshToken);
}

public sealed record RefreshTokenRotationResult(bool Succeeded, User? User);