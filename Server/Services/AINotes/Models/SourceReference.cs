
namespace AINotes.Models;

public class SourceReference
{
    public Guid SourceReferenceId { get; set; }

    public Guid VersionId { get; set; }

    public string FactId { get; set; } = string.Empty;

    public string SectionName { get; set; } = string.Empty;

    public string FactText { get; set; } = string.Empty;

    public string SourceType { get; set; } = string.Empty;

    public string? SourceRecordId { get; set; }

    public string? TranscriptSegmentId { get; set; }

    public int? StartMs { get; set; }

    public int? EndMs { get; set; }

    public string? Speaker { get; set; }

    public string? SourceText { get; set; }

    public decimal? Confidence { get; set; }

    // Navigation property
    public NoteVersion? NoteVersion { get; set; }
}
