
using AINotes.Models;

namespace AINotes.Interfaces;

public interface INoteVersionRepository
{
    Task<NoteVersion?> GetByIdAsync(Guid versionId);

    Task<List<NoteVersion>> GetByNoteIdAsync(Guid noteId);

    Task<NoteVersion?> GetLatestVersionAsync(Guid noteId);

    Task AddAsync(NoteVersion version);
}
