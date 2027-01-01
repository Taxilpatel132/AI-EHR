using AI.EHR.Documents.Domain.Enums;

namespace AI.EHR.Documents.Application.DTOs;

public sealed record ImagePreprocessingDecisionDto(
    int PageNumber,

    DocumentQualityStatus OriginalQualityStatus,

    ImagePreprocessingOptions Options,

    bool RequiresManualReview,

    IReadOnlyList<DocumentQualityIssue> DetectedIssues,

    IReadOnlyList<string> Reasons
)
{
    public bool RequiresPreprocessing =>
        Options.ConvertToGrayscale ||
        Options.EnhanceContrast ||
        Options.BrightnessAdjustment != 0 ||
        Options.ReduceNoise ||
        Options.CorrectSkew ||
        Options.ApplyAdaptiveThreshold;
}