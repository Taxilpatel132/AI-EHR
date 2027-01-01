using System.Runtime.CompilerServices;
using AI.EHR.Documents.Application.DTOs;
using AI.EHR.Documents.Application.Interfaces;

namespace AI.EHR.Documents.Application.Services;

public sealed class DocumentPreprocessingPipeline
    : IDocumentPreprocessingPipeline
{
    private readonly IDocumentPageLoader _pageLoader;

    private readonly IDocumentQualityAnalyzer
        _qualityAnalyzer;

    private readonly IDocumentQualityAssessor
        _qualityAssessor;

    private readonly IImagePreprocessingSelector
        _preprocessingSelector;

    private readonly IImagePreprocessor
        _imagePreprocessor;

    public DocumentPreprocessingPipeline(
        IDocumentPageLoader pageLoader,
        IDocumentQualityAnalyzer qualityAnalyzer,
        IDocumentQualityAssessor qualityAssessor,
        IImagePreprocessingSelector preprocessingSelector,
        IImagePreprocessor imagePreprocessor)
    {
        _pageLoader = pageLoader
            ?? throw new ArgumentNullException(
                nameof(pageLoader));

        _qualityAnalyzer = qualityAnalyzer
            ?? throw new ArgumentNullException(
                nameof(qualityAnalyzer));

        _qualityAssessor = qualityAssessor
            ?? throw new ArgumentNullException(
                nameof(qualityAssessor));

        _preprocessingSelector = preprocessingSelector
            ?? throw new ArgumentNullException(
                nameof(preprocessingSelector));

        _imagePreprocessor = imagePreprocessor
            ?? throw new ArgumentNullException(
                nameof(imagePreprocessor));
    }

    public async
        IAsyncEnumerable<DocumentPreprocessingResultDto>
        ProcessPagesAsync(
            Stream content,
            string contentType,
            [EnumeratorCancellation]
            CancellationToken cancellationToken = default)
    {
        // Validate the supplied document stream.
        ArgumentNullException.ThrowIfNull(content);

        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(contentType))
        {
            throw new ArgumentException(
                "Document content type is required.",
                nameof(contentType));
        }

        if (!content.CanRead || !content.CanSeek)
        {
            throw new ArgumentException(
                "A readable and seekable stream is required.",
                nameof(content));
        }

        int expectedPageNumber = 1;

        // Load and process each page individually.
        await foreach (
            var page in _pageLoader.LoadPagesAsync(
                content,
                contentType,
                cancellationToken))
        {
            cancellationToken
                .ThrowIfCancellationRequested();

            // Verify sequential page numbering.
            if (page.PageNumber != expectedPageNumber)
            {
                throw new InvalidDataException(
                    "Unexpected document page number.");
            }

            // Step 1: Measure original image quality.
            var metrics = _qualityAnalyzer.Analyze(
                page,
                cancellationToken);

            cancellationToken
                .ThrowIfCancellationRequested();

            // Step 2: Identify original quality issues.
            var assessment = _qualityAssessor.Assess(
                metrics,
                cancellationToken);

            cancellationToken
                .ThrowIfCancellationRequested();

            // Step 3: Select appropriate enhancements.
            var decision = _preprocessingSelector.Select(
                assessment,
                cancellationToken);

            cancellationToken
                .ThrowIfCancellationRequested();

            // Verify that the decision belongs
            // to the current page.
            if (decision.PageNumber != page.PageNumber)
            {
                throw new InvalidDataException(
                    "Preprocessing decision page number mismatch.");
            }

            DocumentPageDto processedPage;

            bool preprocessingApplied = false;

            // Step 4: Apply selected enhancements.
            if (decision.RequiresPreprocessing)
            {
                processedPage =
                    _imagePreprocessor.Process(
                        page,
                        decision.Options,
                        cancellationToken);

                preprocessingApplied = true;
            }
            else
            {
                // Preserve readable or non-correctable pages.
                // Return an independent copy of the bytes.
                processedPage = new DocumentPageDto(
                    PageNumber: page.PageNumber,
                    Width: page.Width,
                    Height: page.Height,
                    ImageBytes: page.ImageBytes.ToArray());
            }

            cancellationToken
                .ThrowIfCancellationRequested();

            // Verify processed page identity.
            if (processedPage.PageNumber != page.PageNumber)
            {
                throw new InvalidDataException(
                    "Processed document page number mismatch.");
            }

            // Verify that a usable image was returned.
            if (processedPage.ImageBytes is null ||
                processedPage.ImageBytes.Length == 0)
            {
                throw new InvalidDataException(
                    "Processed document page image is empty.");
            }

            if (processedPage.Width <= 0 ||
                processedPage.Height <= 0)
            {
                throw new InvalidDataException(
                    "Processed document page has invalid dimensions.");
            }

            // Step 5: Reassess quality after preprocessing.
            // Reuse the original assessment when the image
            // has not been modified.
            DocumentQualityAssessmentDto finalAssessment =
                assessment;

            if (preprocessingApplied)
            {
                var finalMetrics =
                    _qualityAnalyzer.Analyze(
                        processedPage,
                        cancellationToken);

                cancellationToken
                    .ThrowIfCancellationRequested();

                finalAssessment =
                    _qualityAssessor.Assess(
                        finalMetrics,
                        cancellationToken);
            }

            cancellationToken
                .ThrowIfCancellationRequested();

            // Step 6: Return the complete processing result.
            yield return new DocumentPreprocessingResultDto(
                ProcessedPage: processedPage,
                OriginalAssessment: assessment,
                Decision: decision,
                PreprocessingApplied: preprocessingApplied,
                FinalAssessment: finalAssessment);

            expectedPageNumber++;
        }

        // Reject documents that produce no pages.
        if (expectedPageNumber == 1)
        {
            throw new InvalidDataException(
                "The document contains no processable pages.");
        }
    }
}