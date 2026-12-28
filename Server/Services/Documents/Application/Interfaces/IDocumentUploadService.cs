using AI.EHR.Documents.Application.DTOs;

namespace AI.EHR.Documents.Application.Interfaces;

public interface IDocumentUploadService
{
    Task<DocumentUploadResponseDto> UploadAsync(
        DocumentUploadRequestDto request,
        Stream content,
        CancellationToken cancellationToken = default);
}