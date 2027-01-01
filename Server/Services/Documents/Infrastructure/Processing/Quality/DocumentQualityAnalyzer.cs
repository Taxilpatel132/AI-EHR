using AI.EHR.Documents.Application.DTOs;
using AI.EHR.Documents.Application.Interfaces;
using ImageMagick;

namespace AI.EHR.Documents.Infrastructure.Processing.Quality;

public sealed class DocumentQualityAnalyzer
    : IDocumentQualityAnalyzer
{
    private const int MaxAnalysisDimension = 1600;

    private const int MaxDocumentDimension = 10000;

    private const long MaxDocumentPixels = 40000000;

    public DocumentQualityMetricsDto Analyze(
        DocumentPageDto page,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        cancellationToken.ThrowIfCancellationRequested();

        if (page.PageNumber <= 0)
        {
            throw new ArgumentException(
                "Invalid document page number.");
        }

        if (page.ImageBytes is null ||
            page.ImageBytes.Length == 0)
        {
            throw new InvalidDataException(
                "Document page image is empty.");
        }

        ValidateDimensions(
            page.Width,
            page.Height);

        using var stream = new MemoryStream(
            page.ImageBytes,
            writable: false);

        var settings = new MagickReadSettings
        {
            Format = MagickFormat.Png,
            FrameIndex = 0,
            FrameCount = 1
        };

        // Inspect the image before full decoding.
        var imageInfo = new MagickImageInfo(
            stream,
            settings);

        ValidateDimensions(
            (int)imageInfo.Width,
            (int)imageInfo.Height);

        if (imageInfo.Width != page.Width ||
            imageInfo.Height != page.Height)
        {
            throw new InvalidDataException(
                "Document page dimensions do not match its metadata.");
        }

        cancellationToken.ThrowIfCancellationRequested();

        stream.Position = 0;

        using var image = new MagickImage(
            stream,
            settings);

        ValidateDimensions(
            (int)image.Width,
            (int)image.Height);

        int originalWidth = (int)image.Width;
        int originalHeight = (int)image.Height;

        if (originalWidth != page.Width ||
            originalHeight != page.Height)
        {
            throw new InvalidDataException(
                "Decoded image dimensions do not match its metadata.");
        }

        long totalPixels =
            (long)originalWidth * originalHeight;

        // Convert to standard RGB color space.
        image.ColorSpace = ColorSpace.sRGB;

        // Composite transparent areas onto a white background.
        // Compatible with Magick.NET 15.x.
        if (image.HasAlpha)
        {
            image.BackgroundColor = MagickColors.White;

            image.Alpha(AlphaAction.Remove);
        }

        // Resize only the analysis copy.
        if (image.Width > MaxAnalysisDimension ||
            image.Height > MaxAnalysisDimension)
        {
            image.Resize(
                MaxAnalysisDimension,
                MaxAnalysisDimension);
        }

        cancellationToken.ThrowIfCancellationRequested();

        int analysisWidth = (int)image.Width;
        int analysisHeight = (int)image.Height;

        using var pixels = image.GetPixels();

        byte[] rgb = pixels.ToByteArray(
            0,
            0,
            image.Width,
            image.Height,
            "RGB")
            ?? throw new InvalidDataException(
                "Unable to read document pixels.");

        int pixelCount =
            checked(analysisWidth * analysisHeight);

        if (rgb.Length != checked(pixelCount * 3))
        {
            throw new InvalidDataException(
                "Unexpected image pixel data length.");
        }

        byte[] grayscale = new byte[pixelCount];

        double sum = 0;
        double sumSquared = 0;

        // Convert RGB pixels to grayscale intensity.
        for (int i = 0; i < pixelCount; i++)
        {
            if (i % 4096 == 0)
            {
                cancellationToken
                    .ThrowIfCancellationRequested();
            }

            int index = i * 3;

            byte gray = (byte)Math.Round(
                0.299 * rgb[index] +
                0.587 * rgb[index + 1] +
                0.114 * rgb[index + 2]);

            grayscale[i] = gray;

            sum += gray;
            sumSquared += (double)gray * gray;
        }

        // Calculate mean grayscale intensity.
        double brightness =
            sum / pixelCount;

        // Calculate standard deviation of pixel intensities.
        double contrast = Math.Sqrt(
            Math.Max(
                0,
                sumSquared / pixelCount -
                brightness * brightness));

        // Calculate variance of Laplacian.
        double sharpness = CalculateSharpness(
            grayscale,
            analysisWidth,
            analysisHeight,
            cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();

        return new DocumentQualityMetricsDto(
            PageNumber: page.PageNumber,
            Width: originalWidth,
            Height: originalHeight,
            TotalPixels: totalPixels,
            AnalysisWidth: analysisWidth,
            AnalysisHeight: analysisHeight,
            Brightness: Math.Round(brightness, 4),
            Contrast: Math.Round(contrast, 4),
            Sharpness: Math.Round(sharpness, 4));
    }

    private static double CalculateSharpness(
        byte[] grayscale,
        int width,
        int height,
        CancellationToken cancellationToken)
    {
        if (width < 3 || height < 3)
        {
            return 0;
        }

        double sum = 0;
        double sumSquared = 0;

        long count = 0;

        // Calculate the discrete Laplacian.
        for (int y = 1; y < height - 1; y++)
        {
            cancellationToken
                .ThrowIfCancellationRequested();

            for (int x = 1; x < width - 1; x++)
            {
                int index = y * width + x;

                int laplacian =
                    grayscale[index - width] +
                    grayscale[index + width] +
                    grayscale[index - 1] +
                    grayscale[index + 1] -
                    4 * grayscale[index];

                sum += laplacian;

                sumSquared +=
                    (double)laplacian * laplacian;

                count++;
            }
        }

        if (count == 0)
        {
            return 0;
        }

        double mean = sum / count;

        return Math.Max(
            0,
            sumSquared / count - mean * mean);
    }

    private static void ValidateDimensions(
        int width,
        int height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new InvalidDataException(
                "Document image has invalid dimensions.");
        }

        if (width > MaxDocumentDimension ||
            height > MaxDocumentDimension)
        {
            throw new InvalidDataException(
                "Document image dimensions exceed the allowed limit.");
        }

        if ((long)width * height > MaxDocumentPixels)
        {
            throw new InvalidDataException(
                "The document image contains too many pixels.");
        }
    }
}