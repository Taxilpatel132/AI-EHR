using Authentication.Models;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Repositories;

public sealed class ExternalLoginRepository(AuthenticationDbContext db) : IExternalLoginRepository
{
    public Task<ExternalLogin?> GetByProviderUserIdAsync(
        string provider,
        string providerUserId,
        CancellationToken cancellationToken) =>
        db.ExternalLogins
            .Include(login => login.User)
            .SingleOrDefaultAsync(
                login => login.Provider == provider && login.ProviderUserId == providerUserId,
                cancellationToken);

    public void Add(ExternalLogin externalLogin) => db.ExternalLogins.Add(externalLogin);
}