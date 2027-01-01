using AI.EHR.Documents.Application.DTOs;
using AI.EHR.Documents.Application.Interfaces;
using AI.EHR.Documents.Infrastructure.Processing.Imaging;
using AI.EHR.Documents.Infrastructure.Processing.Pdf;

namespace AI.EHR.Documents.Infrastructure.Processing;

public sealed class DocumentPageLoader
    : IDocumentPageLoader
{
    private readonly ImageDocumentPageLoader _imageLoader;

    private readonly PdfDocumentPageLoader _pdfLoader;

    public DocumentPageLoader(
        ImageDocumentPageLoader imageLoader,
        PdfDocumentPageLoader pdfLoader)
    {
        _imageLoader = imageLoader;
        _pdfLoader = pdfLoader;
    }

    public IAsyncEnumerable<DocumentPageDto> LoadPagesAsync(
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(contentType))
        {
            throw new ArgumentException(
                "Document content type is required.",
                nameof(contentType));
        }

        string normalizedContentType =
            contentType.Trim().ToLowerInvariant();

        return normalizedContentType switch
        {
            "image/jpeg" or
            "image/png" or
            "image/heic"
                => _imageLoader.LoadPagesAsync(
                    content,
                    normalizedContentType,
                    cancellationToken),

            "application/pdf"
                => _pdfLoader.LoadPagesAsync(
                    content,
                    normalizedContentType,
                    cancellationToken),

            _ => throw new NotSupportedException(
                "The supplied document format is not supported.")
        };
    }
}
