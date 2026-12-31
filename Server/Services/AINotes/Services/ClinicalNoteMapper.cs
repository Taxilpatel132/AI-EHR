
using AINotes.DTOs;
using AINotes.Models;

namespace AINotes.Services;

public static class ClinicalNoteMapper
{
    public static ClinicalNoteResponseDto ToResponseDto(
        ClinicalNote clinicalNote)
    {
        return new ClinicalNoteResponseDto
        {
            NoteId = clinicalNote.NoteId,
            EncounterId = clinicalNote.EncounterId,
            PatientId = clinicalNote.PatientId,
            NoteStatus = clinicalNote.NoteStatus,
            ReviewedBy = clinicalNote.ReviewedBy,
            ReviewStartedAt = clinicalNote.ReviewStartedAt,
            CreatedAt = clinicalNote.CreatedAt,
            UpdatedAt = clinicalNote.UpdatedAt,
            SignedAt = clinicalNote.SignedAt,
            SignedBy = clinicalNote.SignedBy,

            Sections = clinicalNote.Sections
                .OrderBy(s => s.DisplayOrder)
                .Select(s => new NoteSectionResponseDto
                {
                    SectionId = s.SectionId,
                    SectionName = s.SectionName,
                    SectionContent = s.SectionContent,
                    DisplayOrder = s.DisplayOrder
                })
                .ToList()
        };
    }
}
