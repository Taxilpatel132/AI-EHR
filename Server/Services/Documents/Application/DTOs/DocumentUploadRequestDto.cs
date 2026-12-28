using AI.EHR.Documents.Domain.Enums;

namespace AI.EHR.Documents.Application.DTOs;

public sealed class DocumentUploadRequestDto
{
    public string OriginalFileName { get; init; }
        = string.Empty;

    public DocumentSource Source { get; init; }

    public string UploadedBy { get; init; }
        = string.Empty;

    public DocumentType? RequestedType { get; init; }

    public string? RequestedPatientId { get; init; }

    public string? RequestedAppointmentId { get; init; }

    public string? IntakeSessionId { get; init; }
}