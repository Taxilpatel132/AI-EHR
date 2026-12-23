
namespace AINotes.Models;

public class NoteVersion
{
    public Guid VersionId { get; set; }

    public Guid NoteId { get; set; }

    public int VersionNumber { get; set; }

    public string NoteContent { get; set; } = string.Empty;

    public string? ChangeReason { get; set; }

    public DateTime CreatedAt { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    public bool IsSignedVersion { get; set; }

    // Navigation properties
    public ClinicalNote? ClinicalNote { get; set; }

    public ICollection<SourceReference> SourceReferences { get; set; }
        = new List<SourceReference>();
}
