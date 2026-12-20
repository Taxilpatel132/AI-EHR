using Authentication.Models;

namespace Authentication.Repositories;

public interface IExternalLoginRepository
{
    Task<ExternalLogin?> GetByProviderUserIdAsync(string provider, string providerUserId, CancellationToken cancellationToken);
    void Add(ExternalLogin externalLogin);
}