using AI.EHR.Documents.Application.DTOs;

namespace AI.EHR.Documents.Application.Interfaces;

public interface IImagePreprocessingSelector
{
    ImagePreprocessingDecisionDto Select(
        DocumentQualityAssessmentDto assessment,
        CancellationToken cancellationToken = default
    );
}