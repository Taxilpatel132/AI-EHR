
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
        // Check whether a clinical note already exists.
        var existingNote =
            await _clinicalNoteRepository
                .GetByEncounterIdAsync(encounterId);

        // If it exists, return the existing note.
        if (existingNote != null)
        {
            return existingNote;
        }

        // Transcript retrieval and AI note generation
        // will be implemented in the next stages.

        throw new NotImplementedException(
            "Note generation has not been implemented yet.");
    }
}
