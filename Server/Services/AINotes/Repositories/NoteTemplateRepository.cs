
using AINotes.Interfaces;
using AINotes.Models;
using Microsoft.EntityFrameworkCore;

namespace AINotes.Repositories;

public class NoteTemplateRepository : INoteTemplateRepository
{
    private readonly AINotesDbContext _context;

    public NoteTemplateRepository(AINotesDbContext context)
    {
        _context = context;
    }

    public async Task<NoteTemplate?> GetByIdAsync(Guid templateId)
    {
        return await _context.NoteTemplates
            .FirstOrDefaultAsync(t => t.TemplateId == templateId);
    }

    public async Task<NoteTemplate?> GetActiveTemplateAsync(string templateName)
    {
        return await _context.NoteTemplates
            .FirstOrDefaultAsync(t =>
                t.TemplateName == templateName && t.IsActive);
    }

    public async Task<List<NoteTemplate>> GetAllActiveTemplatesAsync()
    {
        return await _context.NoteTemplates
            .Where(t => t.IsActive)
            .ToListAsync();
    }

    public async Task AddAsync(NoteTemplate template)
    {
        await _context.NoteTemplates.AddAsync(template);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(NoteTemplate template)
    {
        _context.NoteTemplates.Update(template);
        await _context.SaveChangesAsync();
    }
}
