
using AINotes.Models;

namespace AINotes.Interfaces;

public interface INoteGenerationService
{
    Task<ClinicalNote?> GetOrGenerateNoteAsync(string encounterId);
}
