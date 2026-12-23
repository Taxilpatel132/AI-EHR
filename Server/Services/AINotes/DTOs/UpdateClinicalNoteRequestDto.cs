
namespace AINotes.DTOs;

public class UpdateClinicalNoteRequestDto
{
    public string NoteContent { get; set; } = string.Empty;

    public string? ChangeReason { get; set; }
}
