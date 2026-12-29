
using AINotes.Interfaces;
using AINotes.Models;

namespace AINotes.Services;

public class NoteGenerationService : INoteGenerationService
{
    private readonly IClinicalNoteRepository _clinicalNoteRepository;

    public NoteGenerationService(
        IClinicalNoteRepository clinicalNoteRepository)
    {
        _clinicalNoteRepository = clinicalNoteRepository;
    }

    public async Task<ClinicalNote?> GetOrGenerateNoteAsync(
    string encounterId)
{
    // Validate the encounter ID.
    if (string.IsNullOrWhiteSpace(encounterId))
    {
        throw new ArgumentException(
            "Encounter ID cannot be empty.",
            nameof(encounterId));
    }

    // Check whether a clinical note already exists.
    var existingNote =
        await _clinicalNoteRepository
            .GetByEncounterIdAsync(encounterId);

    // If it exists, return the existing note.
    if (existingNote != null)
    {
        return existingNote;
    }

    // Note generation will be implemented later.
    throw new NotImplementedException(
        "Note generation has not been implemented yet.");
}
}
