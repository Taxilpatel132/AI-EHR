using AINotes.Models;

namespace AINotes.Interfaces;

public interface IClinicalNoteRepository
{
    Task<ClinicalNote?> GetByEncounterIdAsync(string encounterId);

    Task<ClinicalNote?> GetByIdAsync(Guid noteId);

    Task AddAsync(ClinicalNote clinicalNote);

    Task UpdateAsync(ClinicalNote clinicalNote);

    Task<bool> ExistsForEncounterAsync(string encounterId);
}