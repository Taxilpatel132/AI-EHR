using AINotes.Models;

namespace AINotes.Interfaces;

public interface INoteSigningService
{
    Task<NoteVersion> SignNoteAsync(
        string encounterId,
        string signedBy);
}