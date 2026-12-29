
using AINotes.Models;

namespace AINotes.Interfaces;

public interface INoteSectionRepository
{
    Task<NoteSection?> GetByIdAsync(Guid sectionId);

    Task<List<NoteSection>> GetByNoteIdAsync(Guid noteId);

    Task AddRangeAsync(IEnumerable<NoteSection> sections);

    Task UpdateAsync(NoteSection section);

    Task DeleteByNoteIdAsync(Guid noteId);
}
