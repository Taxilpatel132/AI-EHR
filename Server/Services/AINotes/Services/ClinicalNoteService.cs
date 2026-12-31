
using System.Text.Json;
using AINotes.Interfaces;
using AINotes.Models;

namespace AINotes.Services;

public class ClinicalNoteService : IClinicalNoteService
{
    private readonly AINotesDbContext _context;
    private readonly IClinicalNoteRepository _clinicalNoteRepository;
    private readonly INoteSectionRepository _noteSectionRepository;

    private static readonly string[] RequiredSections =
    {
        "Chief Complaint",
        "HPI",
        "ROS",
        "Medications",
        "Vitals",
        "Physical Examination",
        "Assessment",
        "Plan"
    };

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

        if (document.RootElement.ValueKind != JsonValueKind.Object)
            throw new ArgumentException(
                "Note content must be a JSON object.");

        var receivedSections =
            new Dictionary<string, JsonElement>(
                StringComparer.OrdinalIgnoreCase);

        foreach (var property in document.RootElement.EnumerateObject())
        {
            if (!RequiredSections.Contains(
                property.Name,
                StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    $"Invalid section '{property.Name}'.");
            }

            if (!receivedSections.TryAdd(
                property.Name,
                property.Value))
            {
                throw new ArgumentException(
                    $"Duplicate section '{property.Name}' is not allowed.");
            }
        }

        foreach (var sectionName in RequiredSections)
        {
            if (!receivedSections.ContainsKey(sectionName))
            {
                throw new ArgumentException(
                    $"Required section '{sectionName}' is missing.");
            }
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

        // Always save sections in the predefined order.
        for (int i = 0; i < RequiredSections.Length; i++)
        {
            string sectionName = RequiredSections[i];

            var sectionValue = receivedSections[sectionName];

            string? content = sectionValue.ValueKind switch
            {
                JsonValueKind.String => sectionValue.GetString(),
                JsonValueKind.Null => null,
                _ => sectionValue.GetRawText()
            };

            sections.Add(new NoteSection
            {
                SectionId = Guid.NewGuid(),
                NoteId = clinicalNote.NoteId,
                SectionName = sectionName,
                SectionContent = content,
                DisplayOrder = i + 1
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
