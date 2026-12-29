
namespace AINotes.Models;

public class ClinicalNote
{
    public Guid NoteId { get; set; }

    public string EncounterId { get; set; } = string.Empty;

    public string PatientId { get; set; } = string.Empty;

    public Guid TemplateId { get; set; }

    public string NoteStatus { get; set; } = "Draft";

    public string? ReviewedBy { get; set; }

    public DateTime? ReviewStartedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? SignedAt { get; set; }

    public string? SignedBy { get; set; }

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    // Navigation properties
    public NoteTemplate? Template { get; set; }

    public ICollection<NoteSection> Sections { get; set; }
    = new List<NoteSection>();
    public ICollection<NoteVersion> Versions { get; set; }
        = new List<NoteVersion>();

    public ICollection<PendingChartEntry> PendingChartEntries { get; set; }
        = new List<PendingChartEntry>();
}
