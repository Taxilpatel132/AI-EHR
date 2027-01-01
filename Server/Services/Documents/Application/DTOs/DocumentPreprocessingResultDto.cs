
using AI.EHR.Documents.Domain.Enums;

namespace AI.EHR.Documents.Application.DTOs;

public sealed record DocumentPreprocessingResultDto(
    DocumentPageDto ProcessedPage,
    DocumentQualityAssessmentDto OriginalAssessment,
    ImagePreprocessingDecisionDto Decision,
    bool PreprocessingApplied,
    DocumentQualityAssessmentDto FinalAssessment)
{
    public int PageNumber =>
        ProcessedPage.PageNumber;

    public bool RequiresManualReview =>
        Decision.RequiresManualReview ||
        FinalAssessment.Status !=
            DocumentQualityStatus.Ready;

    public bool IsReadyForOcr =>
        !RequiresManualReview &&
        FinalAssessment.Status ==
            DocumentQualityStatus.Ready;

    public bool QualityIssuesResolved =>
        PreprocessingApplied &&
        OriginalAssessment.Issues.Count > 0 &&
        FinalAssessment.Issues.Count == 0 &&
        IsReadyForOcr;
}
