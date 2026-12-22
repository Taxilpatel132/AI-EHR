using AI.EHR.Documents.Domain.Entities;

namespace AI.EHR.Documents.Application.Interfaces;

public interface IDocumentRepository
{
    Task AddAsync(
        Document document,
        CancellationToken cancellationToken = default);

    Task<Document?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}