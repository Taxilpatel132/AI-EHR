
namespace AINotes.Models;

public class NoteTemplate
{
    public Guid TemplateId { get; set; }

    public string TemplateName { get; set; } = string.Empty;

    public string? TemplateDescription { get; set; }

    public int TemplateVersion { get; set; }

    public string TemplateSchema { get; set; } = string.Empty;

    public string TemplateMapping { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
