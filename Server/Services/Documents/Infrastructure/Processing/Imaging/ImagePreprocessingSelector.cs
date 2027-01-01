using AI.EHR.Documents.Application.DTOs;
using AI.EHR.Documents.Application.Interfaces;
using AI.EHR.Documents.Domain.Enums;

namespace AI.EHR.Documents.Infrastructure.Processing.Imaging;

public sealed class ImagePreprocessingSelector
    : IImagePreprocessingSelector
{
    // Initial conservative brightness adjustments.
    private const double DarkImageBrightnessAdjustment = 15;

    private const double OverexposedImageBrightnessAdjustment = -10;

    public ImagePreprocessingDecisionDto Select(
        DocumentQualityAssessmentDto assessment,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assessment);

        cancellationToken.ThrowIfCancellationRequested();

        ValidateAssessment(assessment);

        var issues = assessment.Issues
            .Distinct()
            .ToArray();

        var reasons = new List<string>();

        var options = new ImagePreprocessingOptions();

        bool requiresManualReview = false;

        // Do not modify documents that already
        // require manual review.
        if (assessment.Status ==
                DocumentQualityStatus.NeedsReview ||
            issues.Contains(
                DocumentQualityIssue.LowResolution) ||
            issues.Contains(
                DocumentQualityIssue.NearlyUniformImage))
        {
            requiresManualReview = true;

            if (issues.Contains(
                    DocumentQualityIssue.LowResolution))
            {
                reasons.Add(
                    "Low resolution cannot reliably be " +
                    "recovered through image enhancement.");
            }

            if (issues.Contains(
                    DocumentQualityIssue.NearlyUniformImage))
            {
                reasons.Add(
                    "The image may be blank or contain " +
                    "insufficient visible information.");
            }

            reasons.Add(
                "Automatic enhancement skipped. " +
                "Manual review is required.");

            return CreateDecision(
                assessment,
                options,
                requiresManualReview,
                issues,
                reasons);
        }

        // Preserve good-quality document pages.
        if (assessment.Status ==
            DocumentQualityStatus.Ready)
        {
            reasons.Add(
                "No quality issues detected. " +
                "Image preprocessing is not required.");

            return CreateDecision(
                assessment,
                options,
                requiresManualReview,
                issues,
                reasons);
        }

        double brightnessAdjustment = 0;

        bool enhanceContrast = false;

        bool tooDark = issues.Contains(
            DocumentQualityIssue.TooDark);

        bool potentiallyOverexposed = issues.Contains(
            DocumentQualityIssue.PotentialOverexposure);

        // Contradictory brightness issues should
        // never result in an arbitrary correction.
        if (tooDark && potentiallyOverexposed)
        {
            throw new ArgumentException(
                "Conflicting brightness quality issues.",
                nameof(assessment));
        }

        // Correct insufficient brightness.
        if (tooDark)
        {
            brightnessAdjustment =
                DarkImageBrightnessAdjustment;

            reasons.Add(
                "Positive brightness adjustment selected " +
                "because the document is too dark.");
        }

        // Apply a conservative negative adjustment
        // to potentially overexposed documents.
        if (potentiallyOverexposed)
        {
            brightnessAdjustment =
                OverexposedImageBrightnessAdjustment;

            reasons.Add(
                "Negative brightness adjustment selected " +
                "because of potential overexposure.");
        }

        // Improve contrast when required.
        if (issues.Contains(
                DocumentQualityIssue.LowContrast))
        {
            enhanceContrast = true;

            reasons.Add(
                "Contrast enhancement selected " +
                "because of low image contrast.");
        }

        // Blur is not equivalent to image noise.
        // Do not automatically apply noise reduction.
        if (issues.Contains(
                DocumentQualityIssue.PotentialBlur))
        {
            requiresManualReview = true;

            reasons.Add(
                "Potential blur detected. " +
                "Manual review is recommended because " +
                "lost detail may not be recoverable.");
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Select only operations supported by
        // the currently available quality measurements.
        options = new ImagePreprocessingOptions(
            ConvertToGrayscale: false,

            EnhanceContrast: enhanceContrast,

            BrightnessAdjustment: brightnessAdjustment,

            ReduceNoise: false,

            CorrectSkew: false,

            ApplyAdaptiveThreshold: false
        );

        if (brightnessAdjustment == 0 &&
            !enhanceContrast)
        {
            reasons.Add(
                "No suitable automatic enhancement " +
                "was identified.");
        }

        return CreateDecision(
            assessment,
            options,
            requiresManualReview,
            issues,
            reasons);
    }

    private static ImagePreprocessingDecisionDto
        CreateDecision(
            DocumentQualityAssessmentDto assessment,
            ImagePreprocessingOptions options,
            bool requiresManualReview,
            DocumentQualityIssue[] issues,
            List<string> reasons)
    {
        return new ImagePreprocessingDecisionDto(
            PageNumber: assessment.Metrics.PageNumber,

            OriginalQualityStatus: assessment.Status,

            Options: options,

            RequiresManualReview: requiresManualReview,

            DetectedIssues: Array.AsReadOnly(issues),

            Reasons: reasons.AsReadOnly()
        );
    }

    private static void ValidateAssessment(
        DocumentQualityAssessmentDto assessment)
    {
        ArgumentNullException.ThrowIfNull(
            assessment.Metrics);

        ArgumentNullException.ThrowIfNull(
            assessment.Issues);

        if (assessment.Metrics.PageNumber <= 0)
        {
            throw new ArgumentException(
                "Invalid document page number.",
                nameof(assessment));
        }

        if (!Enum.IsDefined(assessment.Status))
        {
            throw new ArgumentException(
                "Invalid document quality status.",
                nameof(assessment));
        }

        foreach (var issue in assessment.Issues)
        {
            if (!Enum.IsDefined(issue))
            {
                throw new ArgumentException(
                    "Invalid document quality issue.",
                    nameof(assessment));
            }
        }

        if (assessment.Status ==
                DocumentQualityStatus.Ready &&
            assessment.Issues.Count > 0)
        {
            throw new ArgumentException(
                "A ready document cannot contain " +
                "unresolved quality issues.",
                nameof(assessment));
        }

        if (assessment.Status !=
                DocumentQualityStatus.Ready &&
            assessment.Issues.Count == 0)
        {
            throw new ArgumentException(
                "A non-ready document must contain " +
                "at least one quality issue.",
                nameof(assessment));
        }

        if (assessment.Issues.Contains(
                DocumentQualityIssue.TooDark) &&
            assessment.Issues.Contains(
                DocumentQualityIssue.PotentialOverexposure))
        {
            throw new ArgumentException(
                "Conflicting brightness quality issues.",
                nameof(assessment));
        }
    }
}