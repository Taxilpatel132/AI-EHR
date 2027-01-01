using AI.EHR.Documents.Application.DTOs;
using AI.EHR.Documents.Application.Interfaces;
using AI.EHR.Documents.Domain.Enums;
using Microsoft.Extensions.Options;

namespace AI.EHR.Documents.Infrastructure.Processing.Quality;

public sealed class DocumentQualityAssessor
    : IDocumentQualityAssessor
{
    private readonly DocumentQualityThresholds
        _thresholds;

    public DocumentQualityAssessor(
        IOptions<DocumentQualityThresholds> options)
    {
        ArgumentNullException.ThrowIfNull(options);

        _thresholds = options.Value;

        if (!_thresholds.IsValid())
        {
            throw new InvalidOperationException(
                "Invalid document quality thresholds.");
        }
    }

    public DocumentQualityAssessmentDto Assess(
        DocumentQualityMetricsDto metrics,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(metrics);

        cancellationToken.ThrowIfCancellationRequested();

        ValidateMetrics(metrics);

        var issues = new List<DocumentQualityIssue>();

        // Check original image resolution.
        int shortSide = Math.Min(
            metrics.Width,
            metrics.Height);

        if (shortSide < _thresholds.MinShortSidePixels)
        {
            issues.Add(
                DocumentQualityIssue.LowResolution);
        }

        // Detect dark images.
        if (metrics.Brightness <
            _thresholds.MinBrightness)
        {
            issues.Add(
                DocumentQualityIssue.TooDark);
        }

        // Detect potential overexposure.
        // High brightness alone is insufficient because
        // medical documents commonly have white backgrounds.
        if (metrics.Brightness >
                _thresholds.MaxBrightness &&
            metrics.Contrast <
                _thresholds.MinContrast)
        {
            issues.Add(
                DocumentQualityIssue.PotentialOverexposure);
        }

        // Detect low contrast.
        if (metrics.Contrast <
            _thresholds.MinContrast)
        {
            issues.Add(
                DocumentQualityIssue.LowContrast);
        }

        // Detect potential blur.
        if (metrics.Sharpness <
            _thresholds.MinSharpness)
        {
            issues.Add(
                DocumentQualityIssue.PotentialBlur);
        }

        // Detect nearly uniform images.
        // Such images may be blank or contain
        // insufficient visible information.
        if (metrics.Contrast <
                _thresholds.UniformImageMaxContrast &&
            metrics.Sharpness <
                _thresholds.UniformImageMaxSharpness)
        {
            issues.Add(
                DocumentQualityIssue.NearlyUniformImage);
        }

        cancellationToken.ThrowIfCancellationRequested();

        DocumentQualityStatus status =
            DetermineStatus(issues);

        return new DocumentQualityAssessmentDto(
            Metrics: metrics,
            Status: status,
            Issues: issues.AsReadOnly());
    }

    private static DocumentQualityStatus DetermineStatus(
        IReadOnlyCollection<DocumentQualityIssue> issues)
    {
        // No quality issues detected.
        if (issues.Count == 0)
        {
            return DocumentQualityStatus.Ready;
        }

        // Problems that may require human review.
        if (issues.Contains(
                DocumentQualityIssue.NearlyUniformImage) ||
            issues.Contains(
                DocumentQualityIssue.LowResolution))
        {
            return DocumentQualityStatus.NeedsReview;
        }

        // Other quality problems may benefit
        // from image enhancement.
        return DocumentQualityStatus.NeedsEnhancement;
    }

    private static void ValidateMetrics(
        DocumentQualityMetricsDto metrics)
    {
        if (metrics.PageNumber <= 0)
        {
            throw new ArgumentException(
                "Invalid document page number.",
                nameof(metrics));
        }

        if (metrics.Width <= 0 ||
            metrics.Height <= 0 ||
            metrics.AnalysisWidth <= 0 ||
            metrics.AnalysisHeight <= 0)
        {
            throw new ArgumentException(
                "Invalid document dimensions.",
                nameof(metrics));
        }

        if (metrics.Width > 10000 ||
            metrics.Height > 10000)
        {
            throw new ArgumentException(
                "Document dimensions exceed the allowed limit.",
                nameof(metrics));
        }

        long expectedPixels =
            (long)metrics.Width * metrics.Height;

        if (expectedPixels > 40000000 ||
            metrics.TotalPixels != expectedPixels)
        {
            throw new ArgumentException(
                "Invalid document pixel count.",
                nameof(metrics));
        }

        if (metrics.AnalysisWidth > metrics.Width ||
            metrics.AnalysisHeight > metrics.Height ||
            metrics.AnalysisWidth > 1600 ||
            metrics.AnalysisHeight > 1600)
        {
            throw new ArgumentException(
                "Invalid analysis dimensions.",
                nameof(metrics));
        }

        if (!double.IsFinite(metrics.Brightness) ||
            metrics.Brightness < 0 ||
            metrics.Brightness > 255)
        {
            throw new ArgumentException(
                "Invalid brightness value.",
                nameof(metrics));
        }

        if (!double.IsFinite(metrics.Contrast) ||
            metrics.Contrast < 0 ||
            metrics.Contrast > 127.5)
        {
            throw new ArgumentException(
                "Invalid contrast value.",
                nameof(metrics));
        }

        if (!double.IsFinite(metrics.Sharpness) ||
            metrics.Sharpness < 0)
        {
            throw new ArgumentException(
                "Invalid sharpness value.",
                nameof(metrics));
        }
    }
}