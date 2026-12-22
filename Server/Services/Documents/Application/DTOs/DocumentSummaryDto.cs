using AI.EHR.Documents.Domain.Entities;

namespace AI.EHR.Documents.Application.DTOs;

public record DocumentSummaryDto(
    Guid Id,
    string FileName,
    long FileSizeBytes,
    string DocumentType,
    string Status,
    DateTimeOffset CreatedAtUtc
)
{
    public static DocumentSummaryDto FromEntity(
        Document document)
    {
        return new DocumentSummaryDto(
            document.Id,
            document.OriginalFileName,
            document.FileSizeBytes,
            document.DetectedType.ToString(),
            document.Status.ToString(),
            document.CreatedAtUtc
        );
    }
}