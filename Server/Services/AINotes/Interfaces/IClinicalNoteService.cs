using AINotes.Models;

namespace AINotes.Interfaces;

public interface IClinicalNoteService
{
    Task<ClinicalNote?> GetNoteByEncounterIdAsync(
        string encounterId);

    Task<ClinicalNote> UpdateNoteAsync(
        string encounterId,
        string noteContent);
}