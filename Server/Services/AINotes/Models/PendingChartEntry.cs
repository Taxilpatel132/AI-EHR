
namespace AINotes.Models;

public class PendingChartEntry
{
    public Guid EntryId { get; set; }

    public Guid? NoteId { get; set; }

    public string PatientId { get; set; } = string.Empty;

    public string EntryType { get; set; } = string.Empty;

    public string EntryData { get; set; } = string.Empty;

    public string? EditedData { get; set; }

    public string? FactId { get; set; }

    public string SourceModule { get; set; } = string.Empty;

    public string SourceReference { get; set; } = string.Empty;

    public decimal? Confidence { get; set; }

    public string ReviewStatus { get; set; } = "Pending";

    public string? ReviewedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    // Navigation property
    public ClinicalNote? ClinicalNote { get; set; }
}
