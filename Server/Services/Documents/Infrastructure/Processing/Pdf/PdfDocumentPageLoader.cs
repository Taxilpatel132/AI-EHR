
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using AI.EHR.Documents.Application.DTOs;
using AI.EHR.Documents.Application.Interfaces;
using PDFtoImage;
using SkiaSharp;

namespace AI.EHR.Documents.Infrastructure.Processing.Pdf;

public sealed class PdfDocumentPageLoader
    : IDocumentPageLoader
{
    private const int MaxInputBytes =
        20 * 1024 * 1024;

    private const int MaxPages = 50;

    private const int RenderDpi = 300;

    private const int MaxDimension = 10000;

    private const long MaxPixels = 40000000;

    // Explicit platform guard for native PDF operations
    [SupportedOSPlatformGuard("windows")]
    [SupportedOSPlatformGuard("linux")]
    [SupportedOSPlatformGuard("macos")]
    private static bool IsSupportedPlatform()
    {
        return OperatingSystem.IsWindows() ||
               OperatingSystem.IsLinux() ||
               OperatingSystem.IsMacOS();
    }

    public async IAsyncEnumerable<DocumentPageDto>
        LoadPagesAsync(
            Stream content,
            string contentType,
            [EnumeratorCancellation]
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        cancellationToken.ThrowIfCancellationRequested();

        if (!IsSupportedPlatform())
        {
            throw new PlatformNotSupportedException(
                "PDF processing is supported on Windows, Linux and macOS.");
        }

        // Accept only PDF documents
        if (!string.Equals(
                contentType,
                "application/pdf",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException(
                "The supplied document format is not supported by the PDF loader.");
        }

        // Validate the input stream
        if (!content.CanRead || !content.CanSeek)
        {
            throw new ArgumentException(
                "A readable and seekable stream is required.",
                nameof(content));
        }

        content.Position = 0;

        // Validate compressed file size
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

        using var pdfStream = new MemoryStream(
            buffer,
            writable: false);

        cancellationToken.ThrowIfCancellationRequested();

        // Determine the number of pages
        int pageCount = GetPdfPageCount(pdfStream);

        if (pageCount <= 0)
        {
            throw new InvalidDataException(
                "The PDF does not contain any pages.");
        }

        if (pageCount > MaxPages)
        {
            throw new InvalidDataException(
                $"The PDF contains more than {MaxPages} pages.");
        }

        // Validate all page dimensions before rendering
        for (int pageIndex = 0;
             pageIndex < pageCount;
             pageIndex++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            pdfStream.Position = 0;

            var pageSize = GetPdfPageSize(
                pdfStream,
                pageIndex);

            double expectedWidth = Math.Ceiling(
                pageSize.Width * RenderDpi / 72.0);

            double expectedHeight = Math.Ceiling(
                pageSize.Height * RenderDpi / 72.0);

            ValidateDimensions(
                expectedWidth,
                expectedHeight);
        }

        // Render pages individually
        for (int pageIndex = 0;
             pageIndex < pageCount;
             pageIndex++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            pdfStream.Position = 0;

            var page = RenderPage(
                pdfStream,
                pageIndex);

            cancellationToken.ThrowIfCancellationRequested();

            yield return page;
        }
    }

    // Native PDF page count operation
    private static int GetPdfPageCount(
        Stream pdfStream)
    {
        if (IsSupportedPlatform())
        {
            return Conversion.GetPageCount(
                pdfStream,
                leaveOpen: true);
        }

        throw new PlatformNotSupportedException(
            "PDF page counting is not supported on this platform.");
    }

    // Native PDF page size operation
    private static (double Width, double Height)
        GetPdfPageSize(
            Stream pdfStream,
            int pageIndex)
    {
        if (IsSupportedPlatform())
        {
            var size = Conversion.GetPageSize(
                pdfStream,
                page: pageIndex,
                leaveOpen: true);

            return (size.Width, size.Height);
        }

        throw new PlatformNotSupportedException(
            "PDF page inspection is not supported on this platform.");
    }

    // Native PDF rendering operation
    private static DocumentPageDto RenderPage(
        Stream pdfStream,
        int pageIndex)
    {
        if (IsSupportedPlatform())
        {
            var options = new RenderOptions(
                Dpi: RenderDpi);

            using var bitmap = Conversion.ToImage(
                pdfStream,
                page: pageIndex,
                leaveOpen: true,
                options: options);

            // Validate the actual rendered dimensions
            ValidateDimensions(
                bitmap.Width,
                bitmap.Height);

            using var outputStream =
                new MemoryStream();

            bool encoded = bitmap.Encode(
                outputStream,
                SKEncodedImageFormat.Png,
                100);

            if (!encoded)
            {
                throw new InvalidDataException(
                    $"Unable to encode PDF page {pageIndex + 1}.");
            }

            return new DocumentPageDto(
                PageNumber: pageIndex + 1,
                Width: bitmap.Width,
                Height: bitmap.Height,
                ImageBytes: outputStream.ToArray());
        }

        throw new PlatformNotSupportedException(
            "PDF rendering is not supported on this platform.");
    }

    private static void ValidateDimensions(
        double width,
        double height)
    {
        if (!double.IsFinite(width) ||
            !double.IsFinite(height) ||
            width <= 0 ||
            height <= 0)
        {
            throw new InvalidDataException(
                "The PDF page has invalid dimensions.");
        }

        if (width > MaxDimension ||
            height > MaxDimension)
        {
            throw new InvalidDataException(
                "PDF page dimensions exceed the allowed limit.");
        }

        double totalPixels = width * height;

        if (totalPixels > MaxPixels)
        {
            throw new InvalidDataException(
                "The PDF page contains too many pixels.");
        }
    }
}
