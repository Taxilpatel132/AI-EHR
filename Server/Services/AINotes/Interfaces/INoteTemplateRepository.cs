
using AINotes.Models;

namespace AINotes.Interfaces;

public interface INoteTemplateRepository
{
    Task<NoteTemplate?> GetByIdAsync(Guid templateId);

    Task<NoteTemplate?> GetActiveTemplateAsync(string templateName);

    Task<List<NoteTemplate>> GetAllActiveTemplatesAsync();

    Task AddAsync(NoteTemplate template);

    Task UpdateAsync(NoteTemplate template);
}
