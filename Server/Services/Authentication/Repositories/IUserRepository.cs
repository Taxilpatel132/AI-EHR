using Authentication.Models;

namespace Authentication.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<User?> GetActiveByIdAsync(Guid userId, CancellationToken cancellationToken);
    void Add(User user);
}