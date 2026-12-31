using System.Runtime.CompilerServices;
using AI.EHR.Documents.Application.DTOs;
using AI.EHR.Documents.Application.Interfaces;
using ImageMagick;

namespace AI.EHR.Documents.Infrastructure.Processing.Imaging;

public sealed class ImageDocumentPageLoader
    : IDocumentPageLoader
{
    // Maximum compressed input file size: 20 MiB
    private const int MaxInputBytes =
        20 * 1024 * 1024;

    // Initial development limits
    private const uint MaxDimension = 10000;

    private const ulong MaxPixels = 40000000;

    public async IAsyncEnumerable<DocumentPageDto>
        LoadPagesAsync(
            Stream content,
            string contentType,
            [EnumeratorCancellation]
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        cancellationToken.ThrowIfCancellationRequested();

        if (!content.CanRead || !content.CanSeek)
        {
            throw new ArgumentException(
                "A readable and seekable stream is required.",
                nameof(content));
        }

        // Select only the supported image decoders
        var format = contentType?.ToLowerInvariant() switch
        {
            "image/jpeg" => MagickFormat.Jpeg,
            "image/png" => MagickFormat.Png,
            "image/heic" => MagickFormat.Heic,

            _ => throw new NotSupportedException(
                "The supplied image format is not supported.")
        };

        // Validate input size before allocating memory
        content.Position = 0;

        if (content.Length <= 0 ||
            content.Length > MaxInputBytes)
        {
            throw new InvalidDataException(
                "Invalid document file size.");
        }

        var buffer = new byte[(int)content.Length];

        await content.ReadExactlyAsync(
            buffer.AsMemory(),
            cancellationToken);

        using var imageStream = new MemoryStream(
            buffer,
            writable: false);

        var settings = new MagickReadSettings
        {
            Format = format,
            FrameIndex = 0,
            FrameCount = 1
        };

        // Inspect dimensions before full image decoding
        var imageInfo = new MagickImageInfo(
            imageStream,
            settings);

        ValidateDimensions(
            imageInfo.Width,
            imageInfo.Height);

        cancellationToken.ThrowIfCancellationRequested();

        // Return to the beginning before decoding
        imageStream.Position = 0;

        using var image = new MagickImage(
            imageStream,
            settings);

        ValidateDimensions(
            image.Width,
            image.Height);

        // Correct orientation using image metadata
        image.AutoOrient();

        cancellationToken.ThrowIfCancellationRequested();

        // Remove metadata from the processing copy
        image.Strip();

        // Convert the decoded image to PNG
        byte[] imageBytes =
            image.ToByteArray(MagickFormat.Png);

        cancellationToken.ThrowIfCancellationRequested();

        yield return new DocumentPageDto(
            PageNumber: 1,
            Width: (int)image.Width,
            Height: (int)image.Height,
            ImageBytes: imageBytes);
    }

    private static void ValidateDimensions(
        uint width,
        uint height)
    {
        if (width == 0 || height == 0)
        {
            throw new InvalidDataException(
                "The image has invalid dimensions.");
        }

        if (width > MaxDimension ||
            height > MaxDimension)
        {
            throw new InvalidDataException(
                "Image dimensions exceed the allowed limit.");
        }

        ulong totalPixels = (ulong)width * height;

        if (totalPixels > MaxPixels)
        {
            throw new InvalidDataException(
                "The image contains too many pixels.");
        }
    }
}