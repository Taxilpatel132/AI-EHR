using Authentication.Models;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Repositories;

public sealed class UserRepository(AuthenticationDbContext db) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
        db.Users.SingleOrDefaultAsync(user => user.Email == email, cancellationToken);

    public Task<User?> GetActiveByIdAsync(Guid userId, CancellationToken cancellationToken) =>
        db.Users.AsNoTracking()
            .SingleOrDefaultAsync(user => user.Id == userId && user.IsActive, cancellationToken);

    public void Add(User user) => db.Users.Add(user);
}