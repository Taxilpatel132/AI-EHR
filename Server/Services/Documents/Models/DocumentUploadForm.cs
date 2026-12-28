using System.ComponentModel.DataAnnotations;
using AI.EHR.Documents.Domain.Enums;

namespace AI.EHR.Documents.Models;

public sealed class DocumentUploadForm
{
    [Required]
    public IFormFile File { get; set; } = null!;

    [Required]
    public DocumentSource? Source { get; set; }

    public DocumentType? RequestedType { get; set; }

    [StringLength(100)]
    public string? RequestedPatientId { get; set; }

    [StringLength(100)]
    public string? RequestedAppointmentId { get; set; }

    [StringLength(100)]
    public string? IntakeSessionId { get; set; }
}