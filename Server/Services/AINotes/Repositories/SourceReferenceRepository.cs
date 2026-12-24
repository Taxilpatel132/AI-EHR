
using AINotes.Interfaces;
using AINotes.Models;
using Microsoft.EntityFrameworkCore;

namespace AINotes.Repositories;

public class SourceReferenceRepository : ISourceReferenceRepository
{
    private readonly AINotesDbContext _context;

    public SourceReferenceRepository(AINotesDbContext context)
    {
        _context = context;
    }

    public async Task<SourceReference?> GetByIdAsync(
        Guid sourceReferenceId)
    {
        return await _context.SourceReferences
            .FirstOrDefaultAsync(s =>
                s.SourceReferenceId == sourceReferenceId);
    }

    public async Task<List<SourceReference>> GetByVersionIdAsync(
        Guid versionId)
    {
        return await _context.SourceReferences
            .Where(s => s.VersionId == versionId)
            .ToListAsync();
    }

    public async Task AddRangeAsync(
        List<SourceReference> sourceReferences)
    {
        await _context.SourceReferences.AddRangeAsync(sourceReferences);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteByVersionIdAsync(Guid versionId)
    {
        var sourceReferences = await _context.SourceReferences
            .Where(s => s.VersionId == versionId)
            .ToListAsync();

        _context.SourceReferences.RemoveRange(sourceReferences);

        await _context.SaveChangesAsync();
    }
}
