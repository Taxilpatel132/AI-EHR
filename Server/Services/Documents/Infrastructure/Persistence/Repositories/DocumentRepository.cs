using AI.EHR.Documents.Application.Interfaces;
using AI.EHR.Documents.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AI.EHR.Documents.Infrastructure.Persistence.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly DocumentsDbContext _context;

    public DocumentRepository(
        DocumentsDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        Document document,
        CancellationToken cancellationToken = default)
    {
        await _context.Documents.AddAsync(
            document,
            cancellationToken);

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    public async Task<Document?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Documents
            .AsNoTracking()
            .FirstOrDefaultAsync(
                d => d.Id == id,
                cancellationToken);
    }
}