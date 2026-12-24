
using AINotes.Models;

namespace AINotes.Interfaces;

public interface IPendingChartEntryRepository
{
    Task<PendingChartEntry?> GetByIdAsync(Guid entryId);

    Task<List<PendingChartEntry>> GetByNoteIdAsync(Guid noteId);

    Task<List<PendingChartEntry>> GetByPatientIdAsync(string patientId);

    Task AddRangeAsync(List<PendingChartEntry> entries);

    Task UpdateAsync(PendingChartEntry entry);

    Task<List<PendingChartEntry>> GetAcceptedEntriesByNoteIdAsync(
        Guid noteId);
}
