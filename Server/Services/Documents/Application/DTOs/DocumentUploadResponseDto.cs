using AI.EHR.Documents.Domain.Entities;

namespace AI.EHR.Documents.Application.DTOs;

public sealed record DocumentUploadResponseDto(
    Guid DocumentId,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string Source,
    string? RequestedType,
    string DetectedType,
    string Status,
    DateTimeOffset CreatedAtUtc
)
{
    public static DocumentUploadResponseDto FromEntity(
        Document document)
    {
        return new DocumentUploadResponseDto(
            document.Id,
            document.OriginalFileName,
            document.ContentType,
            document.FileSizeBytes,
            document.Source.ToString(),
            document.RequestedType?.ToString(),
            document.DetectedType.ToString(),
            document.Status.ToString(),
            document.CreatedAtUtc
        );
    }
}