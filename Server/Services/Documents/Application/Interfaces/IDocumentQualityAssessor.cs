using AI.EHR.Documents.Application.DTOs;

namespace AI.EHR.Documents.Application.Interfaces;

public interface IDocumentQualityAssessor
{
    DocumentQualityAssessmentDto Assess(
        DocumentQualityMetricsDto metrics,
        CancellationToken cancellationToken = default
    );
}