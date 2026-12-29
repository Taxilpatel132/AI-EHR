
using System.Text.Json;
using AINotes.Interfaces;
using AINotes.Models;
using Microsoft.EntityFrameworkCore;

namespace AINotes.Services;

public class NoteSigningService : INoteSigningService
{
    private readonly AINotesDbContext _context;
    private readonly IClinicalNoteRepository _clinicalNoteRepository;
    private readonly INoteVersionRepository _noteVersionRepository;

    public NoteSigningService(
        AINotesDbContext context,
        IClinicalNoteRepository clinicalNoteRepository,
        INoteVersionRepository noteVersionRepository)
    {
        _context = context;
        _clinicalNoteRepository = clinicalNoteRepository;
        _noteVersionRepository = noteVersionRepository;
    }

    public async Task<NoteVersion> SignNoteAsync(
        string encounterId,
        string signedBy)
    {
        if (string.IsNullOrWhiteSpace(encounterId))
            throw new ArgumentException("Encounter ID cannot be empty.");

        if (string.IsNullOrWhiteSpace(signedBy))
            throw new ArgumentException("Doctor identity cannot be empty.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var clinicalNote = await _context.ClinicalNotes
                .Include(n => n.Sections)
                .FirstOrDefaultAsync(n => n.EncounterId == encounterId);

            if (clinicalNote == null)
                throw new KeyNotFoundException(
                    "Clinical note was not found.");

            if (clinicalNote.NoteStatus != "InReview")
                throw new InvalidOperationException(
                    "Only notes under review can be signed.");

            if (clinicalNote.Sections == null ||
                !clinicalNote.Sections.Any(s =>
                    !string.IsNullOrWhiteSpace(s.SectionContent)))
            {
                throw new InvalidOperationException(
                    "Cannot sign an empty clinical note.");
            }

            var sectionSnapshot = clinicalNote.Sections
                .OrderBy(s => s.DisplayOrder)
                .Select(s => new
                {
                    s.SectionName,
                    s.SectionContent,
                    s.DisplayOrder
                })
                .ToList();

            string versionContent =
                JsonSerializer.Serialize(sectionSnapshot);

            var latestVersion =
                await _noteVersionRepository
                    .GetLatestVersionAsync(clinicalNote.NoteId);

            int nextVersionNumber =
                (latestVersion?.VersionNumber ?? 0) + 1;

            var signedAt = DateTime.UtcNow;

            var signedVersion = new NoteVersion
            {
                VersionId = Guid.NewGuid(),
                NoteId = clinicalNote.NoteId,
                VersionNumber = nextVersionNumber,
                NoteContent = versionContent,
                ChangeReason = null,
                CreatedAt = signedAt,
                CreatedBy = signedBy,
                IsSignedVersion = true
            };

            await _noteVersionRepository.AddAsync(signedVersion);

            clinicalNote.NoteStatus = "Signed";
            clinicalNote.SignedAt = signedAt;
            clinicalNote.SignedBy = signedBy;
            clinicalNote.UpdatedAt = signedAt;

            await _clinicalNoteRepository.UpdateAsync(clinicalNote);

            await transaction.CommitAsync();

            return signedVersion;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
