namespace Authentication.Repositories;

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public sealed class RepositoryConflictException(string message, Exception innerException)
    : Exception(message, innerException);