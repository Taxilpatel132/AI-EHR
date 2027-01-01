using AI.EHR.Documents.Application.DTOs;

namespace AI.EHR.Documents.Application.Interfaces;

public interface IDocumentPageLoader
{
    IAsyncEnumerable<DocumentPageDto> LoadPagesAsync(
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default
    );
}