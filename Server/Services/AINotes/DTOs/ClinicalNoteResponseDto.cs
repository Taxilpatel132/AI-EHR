
namespace AINotes.DTOs;

public class ClinicalNoteResponseDto
{
    public Guid NoteId { get; set; }

    public string EncounterId { get; set; } = string.Empty;

    public string PatientId { get; set; } = string.Empty;

    public string NoteStatus { get; set; } = string.Empty;

    public int? LatestVersionNumber { get; set; }

    public bool IsSigned { get; set; }

    public string? ReviewedBy { get; set; }

    public DateTime? ReviewStartedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? SignedAt { get; set; }

    public string? SignedBy { get; set; }

    public List<NoteSectionResponseDto> Sections { get; set; }
        = new();

    public List<SourceReferenceResponseDto> SourceReferences { get; set; }
        = new();

    public List<PendingChartEntryResponseDto> PendingChartEntries { get; set; }
        = new();
}
