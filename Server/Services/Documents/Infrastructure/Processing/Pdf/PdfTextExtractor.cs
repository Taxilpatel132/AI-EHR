using System.Runtime.CompilerServices;
using AI.EHR.Documents.Application.DTOs;
using AI.EHR.Documents.Application.Interfaces;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace AI.EHR.Documents.Infrastructure.Processing.Pdf;

public sealed class PdfTextExtractor
    : IPdfTextExtractor
{
    // Maximum compressed PDF input size: 20 MiB
    private const int MaxInputBytes =
        20 * 1024 * 1024;

    // Initial development page limit
    private const int MaxPages = 50;

    public async IAsyncEnumerable<PdfTextPageDto>
        ExtractPagesAsync(
            Stream content,
            [EnumeratorCancellation]
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        cancellationToken.ThrowIfCancellationRequested();

        // Validate stream capabilities
        if (!content.CanRead || !content.CanSeek)
        {
            throw new ArgumentException(
                "A readable and seekable stream is required.",
                nameof(content));
        }

        // Start reading from the beginning
        content.Position = 0;

        // Validate input file size
        if (content.Length <= 0 ||
            content.Length > MaxInputBytes)
        {
            throw new InvalidDataException(
                "Invalid PDF file size.");
        }

        // Create an independent processing copy
        var buffer = new byte[(int)content.Length];

        await content.ReadExactlyAsync(
            buffer.AsMemory(),
            cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

        // Open the PDF using strict parsing
        using var document = PdfDocument.Open(
            buffer,
            ParsingOptions.LenientParsingOff);

        // Reject encrypted documents
        if (document.IsEncrypted)
        {
            throw new InvalidDataException(
                "Encrypted PDF documents are not supported.");
        }

        int pageCount = document.NumberOfPages;

        // Validate page count
        if (pageCount <= 0)
        {
            throw new InvalidDataException(
                "The PDF does not contain any pages.");
        }

        if (pageCount > MaxPages)
        {
            throw new InvalidDataException(
                "The PDF contains more than 50 pages.");
        }

        // Extract text from each PDF page
        for (int pageNumber = 1;
             pageNumber <= pageCount;
             pageNumber++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var page = document.GetPage(pageNumber);

            // Extract text using content-order analysis
            string text =
                ContentOrderTextExtractor.GetText(page);

            text = text.Trim();

            cancellationToken.ThrowIfCancellationRequested();

            int characterCount = text.Count(
                character =>
                    !char.IsWhiteSpace(character) &&
                    !char.IsControl(character));

            bool hasEmbeddedText =
                characterCount > 0;

            yield return new PdfTextPageDto(
                PageNumber: pageNumber,
                Text: text,
                CharacterCount: characterCount,
                HasEmbeddedText: hasEmbeddedText);
        }
    }
}