
namespace AINotes.DTOs;

public class PendingChartEntryResponseDto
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

    public string ReviewStatus { get; set; } = string.Empty;

    public string? ReviewedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }
}
