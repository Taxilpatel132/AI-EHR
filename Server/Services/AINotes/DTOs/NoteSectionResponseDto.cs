
namespace AINotes.DTOs;

public class NoteSectionResponseDto
{
    public Guid SectionId { get; set; }

    public string SectionName { get; set; } = string.Empty;

    public string? SectionContent { get; set; }

    public int DisplayOrder { get; set; }
}
