
using AI.EHR.Documents.Application.DTOs;

namespace AI.EHR.Documents.Application.Interfaces;

public interface IDocumentPreprocessingPipeline
{
    IAsyncEnumerable<DocumentPreprocessingResultDto>
        ProcessPagesAsync(
            Stream content,
            string contentType,
            CancellationToken cancellationToken = default
        );
}
