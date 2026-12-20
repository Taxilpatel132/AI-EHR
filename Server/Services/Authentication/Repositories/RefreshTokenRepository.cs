using System.Data;
using Authentication.Models;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Repositories;

public sealed class RefreshTokenRepository(AuthenticationDbContext db) : IRefreshTokenRepository
{
    public Task<RefreshToken?> GetByHashWithUserAsync(string tokenHash, CancellationToken cancellationToken) =>
        db.RefreshTokens
            .AsNoTracking()
            .Include(token => token.User)
            .SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

    public Task<RefreshToken?> GetByUserAndHashAsync(
        Guid userId,
        string tokenHash,
        CancellationToken cancellationToken) =>
        db.RefreshTokens.SingleOrDefaultAsync(
            token => token.UserId == userId && token.TokenHash == tokenHash,
            cancellationToken);

    public async Task<RefreshTokenRotationResult> RotateAsync(
        string tokenHash,
        RefreshToken replacement,
        DateTime now,
        CancellationToken cancellationToken)
    {
        // Serialize rotations so concurrent uses of the same refresh token cannot both succeed.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var current = await db.RefreshTokens
            .Include(token => token.User)
            .SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);
        if (current is null)
        {
            return new RefreshTokenRotationResult(false, null);
        }

        // Reuse of an expired or revoked token invalidates every still-active token in its family.
        if (current.RevokedAt is not null || current.ExpiresAt <= now || !current.User.IsActive)
        {
            var family = await db.RefreshTokens
                .Where(token => token.TokenFamilyId == current.TokenFamilyId && token.RevokedAt == null)
                .ToListAsync(cancellationToken);
            foreach (var token in family)
            {
                token.RevokedAt = now;
            }

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return new RefreshTokenRotationResult(false, null);
        }

        replacement.UserId = current.UserId;
        replacement.TokenFamilyId = current.TokenFamilyId;
        current.RevokedAt = now;
        current.ReplacedByTokenId = replacement.Id;
        db.RefreshTokens.Add(replacement);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new RefreshTokenRotationResult(true, current.User);
    }

    public async Task RevokeFamilyAsync(
        Guid userId,
        Guid familyId,
        DateTime revokedAt,
        CancellationToken cancellationToken)
    {
        await db.RefreshTokens
            .Where(token => token.UserId == userId && token.TokenFamilyId == familyId && token.RevokedAt == null)
            .ExecuteUpdateAsync(update => update.SetProperty(token => token.RevokedAt, revokedAt), cancellationToken);
    }

    public void Add(RefreshToken refreshToken) => db.RefreshTokens.Add(refreshToken);
}