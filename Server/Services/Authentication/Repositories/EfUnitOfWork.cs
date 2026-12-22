using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Authentication.Models;

namespace Authentication.Repositories;

public sealed class EfUnitOfWork(AuthenticationDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new RepositoryConflictException("A unique value already exists.", exception);
        }
    }
}