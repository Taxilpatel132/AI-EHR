
using AINotes.Interfaces;
using AINotes.Models;
using Microsoft.EntityFrameworkCore;

namespace AINotes.Repositories;

public class PendingChartEntryRepository : IPendingChartEntryRepository
{
    private readonly AINotesDbContext _context;

    public PendingChartEntryRepository(AINotesDbContext context)
    {
        _context = context;
    }

    public async Task<PendingChartEntry?> GetByIdAsync(Guid entryId)
    {
        return await _context.PendingChartEntries
            .FirstOrDefaultAsync(e => e.EntryId == entryId);
    }

    public async Task<List<PendingChartEntry>> GetByNoteIdAsync(
        Guid noteId)
    {
        return await _context.PendingChartEntries
            .Where(e => e.NoteId == noteId)
            .ToListAsync();
    }

    public async Task<List<PendingChartEntry>> GetByPatientIdAsync(
        string patientId)
    {
        return await _context.PendingChartEntries
            .Where(e => e.PatientId == patientId)
            .ToListAsync();
    }

    public async Task AddRangeAsync(List<PendingChartEntry> entries)
    {
        await _context.PendingChartEntries.AddRangeAsync(entries);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PendingChartEntry entry)
    {
        _context.PendingChartEntries.Update(entry);
        await _context.SaveChangesAsync();
    }

    public async Task<List<PendingChartEntry>>
        GetAcceptedEntriesByNoteIdAsync(Guid noteId)
    {
        return await _context.PendingChartEntries
            .Where(e =>
                e.NoteId == noteId &&
                e.ReviewStatus == "Accepted" &&
                e.ProcessedAt == null)
            .ToListAsync();
    }
}
