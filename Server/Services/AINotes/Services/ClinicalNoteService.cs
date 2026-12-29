
using System.Text.Json;
using AINotes.Interfaces;
using AINotes.Models;
using Microsoft.EntityFrameworkCore;

namespace AINotes.Services;

public class ClinicalNoteService : IClinicalNoteService
{
    private readonly AINotesDbContext _context;
    private readonly IClinicalNoteRepository _clinicalNoteRepository;
    private readonly INoteSectionRepository _noteSectionRepository;

    public ClinicalNoteService(
        AINotesDbContext context,
        IClinicalNoteRepository clinicalNoteRepository,
        INoteSectionRepository noteSectionRepository)
    {
        _context = context;
        _clinicalNoteRepository = clinicalNoteRepository;
        _noteSectionRepository = noteSectionRepository;
    }

    // Retrieve a clinical note with its sections.
    public async Task<ClinicalNote?> GetNoteByEncounterIdAsync(
        string encounterId)
    {
        if (string.IsNullOrWhiteSpace(encounterId))
        {
            throw new ArgumentException(
                "Encounter ID cannot be empty.",
                nameof(encounterId));
        }

        var clinicalNote =
            await _clinicalNoteRepository
                .GetByEncounterIdAsync(encounterId);

        if (clinicalNote == null)
            return null;

        clinicalNote.Sections =
            await _noteSectionRepository
                .GetByNoteIdAsync(clinicalNote.NoteId);

        return clinicalNote;
    }

    // Update clinical note sections.
    public async Task<ClinicalNote> UpdateNoteAsync(
        string encounterId,
        string noteContent)
    {
        if (string.IsNullOrWhiteSpace(encounterId))
            throw new ArgumentException(
                "Encounter ID cannot be empty.");

        if (string.IsNullOrWhiteSpace(noteContent))
            throw new ArgumentException(
                "Note content cannot be empty.");

        using var document = JsonDocument.Parse(noteContent);

        if (document.RootElement.ValueKind != JsonValueKind.Object ||
            !document.RootElement.EnumerateObject().Any())
        {
            throw new ArgumentException(
                "Note content must be a non-empty JSON object.");
        }

        var clinicalNote =
            await _clinicalNoteRepository
                .GetByEncounterIdAsync(encounterId);

        if (clinicalNote == null)
            throw new KeyNotFoundException(
                "Clinical note was not found.");

        if (clinicalNote.NoteStatus == "Signed")
            throw new InvalidOperationException(
                "A signed clinical note cannot be edited.");

        var sections = new List<NoteSection>();

        int displayOrder = 1;

        foreach (var property in
                 document.RootElement.EnumerateObject())
        {
            string? content = property.Value.ValueKind switch
            {
                JsonValueKind.String => property.Value.GetString(),
                JsonValueKind.Null => null,
                _ => property.Value.GetRawText()
            };

            sections.Add(new NoteSection
            {
                SectionId = Guid.NewGuid(),
                NoteId = clinicalNote.NoteId,
                SectionName = property.Name,
                SectionContent = content,
                DisplayOrder = displayOrder++
            });
        }

        // Keep all database changes within one transaction.
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            await _noteSectionRepository
                .DeleteByNoteIdAsync(clinicalNote.NoteId);

            await _noteSectionRepository
                .AddRangeAsync(sections);

            clinicalNote.UpdatedAt = DateTime.UtcNow;

            await _clinicalNoteRepository
                .UpdateAsync(clinicalNote);

            await transaction.CommitAsync();

            clinicalNote.Sections = sections;

            return clinicalNote;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
