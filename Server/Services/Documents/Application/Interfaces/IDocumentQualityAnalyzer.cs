using AI.EHR.Documents.Application.DTOs;

namespace AI.EHR.Documents.Application.Interfaces;

public interface IDocumentQualityAnalyzer
{
    DocumentQualityMetricsDto Analyze(
        DocumentPageDto page,
        CancellationToken cancellationToken = default
    );
}