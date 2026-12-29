namespace AINotes.Models;

public class NoteSection
{
    public Guid SectionId { get; set; }

    public Guid NoteId { get; set; }

    public string SectionName { get; set; } = string.Empty;

    public string? SectionContent { get; set; }

    public int DisplayOrder { get; set; }

    // Navigation property
    public ClinicalNote? ClinicalNote { get; set; }
}