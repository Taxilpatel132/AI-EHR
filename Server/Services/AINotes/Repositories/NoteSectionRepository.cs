
using AINotes.Interfaces;
using AINotes.Models;
using Microsoft.EntityFrameworkCore;

namespace AINotes.Repositories;

public class NoteSectionRepository : INoteSectionRepository
{
    private readonly AINotesDbContext _context;

    public NoteSectionRepository(AINotesDbContext context)
    {
        _context = context;
    }

    public async Task<NoteSection?> GetByIdAsync(Guid sectionId)
    {
        return await _context.NoteSections
            .FirstOrDefaultAsync(s => s.SectionId == sectionId);
    }

    public async Task<List<NoteSection>> GetByNoteIdAsync(Guid noteId)
    {
        return await _context.NoteSections
            .Where(s => s.NoteId == noteId)
            .OrderBy(s => s.DisplayOrder)
            .ToListAsync();
    }

    public async Task AddRangeAsync(IEnumerable<NoteSection> sections)
    {
        await _context.NoteSections.AddRangeAsync(sections);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(NoteSection section)
    {
        _context.NoteSections.Update(section);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteByNoteIdAsync(Guid noteId)
    {
        var sections = await _context.NoteSections
            .Where(s => s.NoteId == noteId)
            .ToListAsync();

        _context.NoteSections.RemoveRange(sections);
        await _context.SaveChangesAsync();
    }
}
