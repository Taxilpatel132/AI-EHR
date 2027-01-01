using AI.EHR.Documents.Application.DTOs;

namespace AI.EHR.Documents.Application.Interfaces;

public interface IPdfTextExtractor
{
    IAsyncEnumerable<PdfTextPageDto> ExtractPagesAsync(
        Stream content,
        CancellationToken cancellationToken = default
    );
}