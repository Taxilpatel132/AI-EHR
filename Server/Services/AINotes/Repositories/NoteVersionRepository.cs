
using AINotes.Interfaces;
using AINotes.Models;
using Microsoft.EntityFrameworkCore;

namespace AINotes.Repositories;

public class NoteVersionRepository : INoteVersionRepository
{
    private readonly AINotesDbContext _context;

    public NoteVersionRepository(AINotesDbContext context)
    {
        _context = context;
    }

    public async Task<NoteVersion?> GetByIdAsync(Guid versionId)
    {
        return await _context.NoteVersions
            .FirstOrDefaultAsync(v => v.VersionId == versionId);
    }

    public async Task<List<NoteVersion>> GetByNoteIdAsync(Guid noteId)
    {
        return await _context.NoteVersions
            .Where(v => v.NoteId == noteId)
            .OrderBy(v => v.VersionNumber)
            .ToListAsync();
    }

    public async Task<NoteVersion?> GetLatestVersionAsync(Guid noteId)
    {
        return await _context.NoteVersions
            .Where(v => v.NoteId == noteId)
            .OrderByDescending(v => v.VersionNumber)
            .FirstOrDefaultAsync();
    }

    public async Task AddAsync(NoteVersion version)
    {
        await _context.NoteVersions.AddAsync(version);
        await _context.SaveChangesAsync();
    }
}
