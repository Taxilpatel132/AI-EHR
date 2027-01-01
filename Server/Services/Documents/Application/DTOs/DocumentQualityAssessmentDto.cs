using AI.EHR.Documents.Domain.Enums;

namespace AI.EHR.Documents.Application.DTOs;

public sealed record DocumentQualityAssessmentDto(
    DocumentQualityMetricsDto Metrics,

    DocumentQualityStatus Status,

    IReadOnlyList<DocumentQualityIssue> Issues
);