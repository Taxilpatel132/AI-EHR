
using AINotes.Interfaces;
using AINotes.Models;
using Microsoft.EntityFrameworkCore;

namespace AINotes.Repositories;

public class ClinicalNoteRepository : IClinicalNoteRepository
{
    private readonly AINotesDbContext _context;

    public ClinicalNoteRepository(AINotesDbContext context)
    {
        _context = context;
    }

    public async Task<ClinicalNote?> GetByEncounterIdAsync(string encounterId)
    {
        return await _context.ClinicalNotes
            .FirstOrDefaultAsync(n => n.EncounterId == encounterId);
    }

    public async Task<ClinicalNote?> GetByIdAsync(Guid noteId)
    {
        return await _context.ClinicalNotes
            .FirstOrDefaultAsync(n => n.NoteId == noteId);
    }

    public async Task AddAsync(ClinicalNote clinicalNote)
    {
        await _context.ClinicalNotes.AddAsync(clinicalNote);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(ClinicalNote clinicalNote)
    {
        _context.ClinicalNotes.Update(clinicalNote);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> ExistsForEncounterAsync(string encounterId)
    {
        return await _context.ClinicalNotes
            .AnyAsync(n => n.EncounterId == encounterId);
    }
}
