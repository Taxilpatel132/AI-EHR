using AI.EHR.Documents.Application.DTOs;
using AI.EHR.Documents.Application.Interfaces;
using ImageMagick;

namespace AI.EHR.Documents.Infrastructure.Processing.Imaging;

public sealed class ImagePreprocessor
    : IImagePreprocessor
{
    private const int MaxDimension = 10000;

    private const long MaxPixels = 40000000;

    private const double MinBrightnessAdjustment = -30;

    private const double MaxBrightnessAdjustment = 30;

    private const uint NoiseFilterWidth = 3;

    private const uint NoiseFilterHeight = 3;

    // Deskewing configuration.
    private const int MaxSkewAnalysisDimension = 800;

    private const double MaxSkewSearchAngle = 30;

    private const double SkewSearchStep = 0.25;

    private const double MinCorrectionAngle = 0.25;

    private const double MaxCorrectionAngle = 10;

    private const double MaxResidualSkew = 1.5;

    private const double MinSkewConfidenceRatio = 1.15;

    public DocumentPageDto Process(
        DocumentPageDto page,
        ImagePreprocessingOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        ArgumentNullException.ThrowIfNull(options);

        cancellationToken.ThrowIfCancellationRequested();

        ValidateOptions(options);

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

        // Inspect image metadata before decoding.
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

        // Decode an independent processing copy.
        using var image = new MagickImage(
            stream,
            settings);

        ValidateDimensions(
            (int)image.Width,
            (int)image.Height);

        if (image.Width != page.Width ||
            image.Height != page.Height)
        {
            throw new InvalidDataException(
                "Decoded image dimensions do not match its metadata.");
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Return an independent byte-for-byte copy
        // when all enhancements are disabled.
        if (!options.ConvertToGrayscale &&
            !options.EnhanceContrast &&
            options.BrightnessAdjustment == 0 &&
            !options.ReduceNoise &&
            !options.CorrectSkew &&
            !options.ApplyAdaptiveThreshold)
        {
            return new DocumentPageDto(
                PageNumber: page.PageNumber,
                Width: page.Width,
                Height: page.Height,
                ImageBytes: page.ImageBytes.ToArray());
        }

        // Standardize the processing color space.
        image.ColorSpace = ColorSpace.sRGB;

        // Composite transparent areas onto white.
        if (image.HasAlpha)
        {
            image.BackgroundColor = MagickColors.White;

            image.Alpha(AlphaAction.Remove);
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Step 1: Grayscale conversion.
        if (options.ConvertToGrayscale)
        {
            image.ColorSpace = ColorSpace.Gray;
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Step 2: Brightness correction.
        if (options.BrightnessAdjustment != 0)
        {
            image.BrightnessContrast(
                new Percentage(
                    options.BrightnessAdjustment),
                new Percentage(0));
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Step 3: Contrast enhancement.
        if (options.EnhanceContrast)
        {
            image.Contrast();
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Step 4: Noise reduction using a median filter.
        if (options.ReduceNoise)
        {
            image.Statistic(
                StatisticType.Median,
                NoiseFilterWidth,
                NoiseFilterHeight);
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Step 5: Reliable deskewing.
        // Use an independent candidate so that an
        // unsuccessful correction can be discarded.
        using var candidate = options.CorrectSkew
            ? new MagickImage(image)
            : null;

        var outputImage = image;

        if (candidate is not null &&
            TryCorrectSkew(
                candidate,
                cancellationToken))
        {
            outputImage = candidate;
        }

        cancellationToken.ThrowIfCancellationRequested();

        ValidateDimensions(
            (int)outputImage.Width,
            (int)outputImage.Height);

        // Step 6: Adaptive thresholding on the selected
        // working image, after any accepted deskewing.
        if (options.ApplyAdaptiveThreshold)
        {
            AdaptiveThresholding.Apply(
                outputImage,
                options.AdaptiveThresholdWindowSize,
                options.AdaptiveThresholdConstant,
                cancellationToken);
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Remove metadata from the processing copy.
        outputImage.Strip();

        // Encode the final result as PNG.
        byte[] processedBytes =
            outputImage.ToByteArray(MagickFormat.Png);

        cancellationToken.ThrowIfCancellationRequested();

        return new DocumentPageDto(
            PageNumber: page.PageNumber,
            Width: (int)outputImage.Width,
            Height: (int)outputImage.Height,
            ImageBytes: processedBytes);
    }

    // ------------------------------------------------
    // Apply deskewing only when the measured angle
    // is reliable and within the permitted range.
    // ------------------------------------------------

    private static bool TryCorrectSkew(
        MagickImage candidate,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        double? before = EstimateSkew(
            candidate,
            cancellationToken);

        // No reliable angle was detected.
        if (!before.HasValue)
        {
            return false;
        }

        double absoluteAngle =
            Math.Abs(before.Value);

        // The document is already straight.
        if (absoluteAngle < MinCorrectionAngle)
        {
            return false;
        }

        // Excessive skew must not be corrected.
        if (absoluteAngle > MaxCorrectionAngle)
        {
            return false;
        }

        // Validate the expected rotated canvas before
        // performing the native rotation operation.
        if (!CanRotateSafely(
                candidate.Width,
                candidate.Height,
                before.Value))
        {
            return false;
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Fill newly exposed corners with white.
        candidate.BackgroundColor =
            MagickColors.White;

        // Rotate in the opposite direction.
        candidate.Rotate(-before.Value);

        cancellationToken.ThrowIfCancellationRequested();

        if (candidate.HasAlpha)
        {
            candidate.BackgroundColor =
                MagickColors.White;

            candidate.Alpha(AlphaAction.Remove);
        }

        // Validate actual output dimensions.
        ValidateDimensions(
            (int)candidate.Width,
            (int)candidate.Height);

        // Independently measure the result.
        double? after = EstimateSkew(
            candidate,
            cancellationToken);

        if (!after.HasValue)
        {
            return false;
        }

        double residualAngle =
            Math.Abs(after.Value);

        // Reject a correction that leaves
        // significant residual skew.
        if (residualAngle > MaxResidualSkew)
        {
            return false;
        }

        // Reject a correction that did not
        // actually improve document alignment.
        if (absoluteAngle - residualAngle <
            SkewSearchStep)
        {
            return false;
        }

        cancellationToken.ThrowIfCancellationRequested();

        return true;
    }

    // ------------------------------------------------
    // Estimate document skew using horizontal
    // projection profiles.
    // ------------------------------------------------

    private static double? EstimateSkew(
        MagickImage source,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // Only the analysis copy is resized.
        using var analysis = new MagickImage(source);

        analysis.ColorSpace = ColorSpace.sRGB;

        if (analysis.HasAlpha)
        {
            analysis.BackgroundColor =
                MagickColors.White;

            analysis.Alpha(AlphaAction.Remove);
        }

        if (analysis.Width > MaxSkewAnalysisDimension ||
            analysis.Height > MaxSkewAnalysisDimension)
        {
            analysis.Resize(
                MaxSkewAnalysisDimension,
                MaxSkewAnalysisDimension);
        }

        int width = (int)analysis.Width;

        int height = (int)analysis.Height;

        if (width < 32 || height < 32)
        {
            return null;
        }

        cancellationToken.ThrowIfCancellationRequested();

        using var pixels = analysis.GetPixels();

        byte[] rgb = pixels.ToByteArray(
            0,
            0,
            analysis.Width,
            analysis.Height,
            "RGB")
            ?? throw new InvalidDataException(
                "Unable to read document pixels.");

        int pixelCount = checked(width * height);

        if (rgb.Length != checked(pixelCount * 3))
        {
            throw new InvalidDataException(
                "Unexpected image pixel data length.");
        }

        // Convert the analysis copy to grayscale values.
        byte[] grayscale = new byte[pixelCount];

        int minimum = 255;

        int maximum = 0;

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

            minimum = Math.Min(minimum, gray);

            maximum = Math.Max(maximum, gray);
        }

        // Reject nearly uniform images.
        if (maximum - minimum < 30)
        {
            return null;
        }

        // Calculate a foreground threshold.
        double threshold =
            (minimum + maximum) / 2.0;

        var foreground =
            new List<(int X, int Y)>();

        int sampledPixels = 0;

        // Sample every second pixel to reduce
        // computation and memory requirements.
        for (int y = 0; y < height; y += 2)
        {
            cancellationToken
                .ThrowIfCancellationRequested();

            for (int x = 0; x < width; x += 2)
            {
                sampledPixels++;

                if (grayscale[y * width + x] <
                    threshold)
                {
                    foreground.Add((x, y));
                }
            }
        }

        // Insufficient foreground information.
        if (foreground.Count < 100)
        {
            return null;
        }

        double foregroundRatio =
            (double)foreground.Count /
            sampledPixels;

        // Reject predominantly dark images,
        // which are unsuitable for this estimator.
        if (foregroundRatio > 0.65)
        {
            return null;
        }

        int searchSteps = (int)Math.Round(
            MaxSkewSearchAngle /
            SkewSearchStep);

        int candidateCount =
            searchSteps * 2 + 1;

        double[] scores =
            new double[candidateCount];

        double bestScore = double.MinValue;

        int bestIndex = 0;

        int offset = width + 4;

        int[] bins =
            new int[height + 2 * offset + 8];

        // Search a wider range than the permitted
        // correction range to detect excessive skew.
        for (int i = 0; i < candidateCount; i++)
        {
            cancellationToken
                .ThrowIfCancellationRequested();

            double angle =
                (i - searchSteps) *
                SkewSearchStep;

            double slope = Math.Tan(
                angle * Math.PI / 180);

            Array.Clear(bins, 0, bins.Length);

            foreach (var point in foreground)
            {
                int row = (int)Math.Round(
                    point.Y -
                    (point.X - width / 2.0) *
                    slope)
                    + offset;

                if (row >= 0 &&
                    row < bins.Length)
                {
                    bins[row]++;
                }
            }

            double score = 0;

            foreach (int count in bins)
            {
                score +=
                    (double)count * count;
            }

            scores[i] = score;

            if (score > bestScore)
            {
                bestScore = score;

                bestIndex = i;
            }
        }

        // A best angle at the search boundary
        // indicates uncertain or excessive rotation.
        if (bestIndex == 0 ||
            bestIndex == candidateCount - 1)
        {
            return null;
        }

        // Compare the best score with alternative
        // angles at least 3 degrees away.
        int exclusionSteps = (int)Math.Ceiling(
            3.0 / SkewSearchStep);

        double alternativeScore = 0;

        for (int i = 0; i < candidateCount; i++)
        {
            if (Math.Abs(i - bestIndex) <
                exclusionSteps)
            {
                continue;
            }

            alternativeScore = Math.Max(
                alternativeScore,
                scores[i]);
        }

        if (bestScore <= 0 ||
            alternativeScore <= 0)
        {
            return null;
        }

        double confidenceRatio =
            bestScore / alternativeScore;

        // Do not rotate if multiple angles
        // have similarly strong alignment scores.
        if (confidenceRatio <
            MinSkewConfidenceRatio)
        {
            return null;
        }

        double estimatedAngle =
            (bestIndex - searchSteps) *
            SkewSearchStep;

        cancellationToken.ThrowIfCancellationRequested();

        return estimatedAngle;
    }

    // ------------------------------------------------
    // Check the dimensions of the expected
    // expanded rotation canvas.
    // ------------------------------------------------

    private static bool CanRotateSafely(
        uint width,
        uint height,
        double angle)
    {
        double radians =
            Math.Abs(angle) *
            Math.PI / 180;

        double cosine =
            Math.Abs(Math.Cos(radians));

        double sine =
            Math.Abs(Math.Sin(radians));

        // Include a small conservative padding
        // allowance for raster rounding.
        double expectedWidth = Math.Ceiling(
            width * cosine +
            height * sine) + 4;

        double expectedHeight = Math.Ceiling(
            width * sine +
            height * cosine) + 4;

        return expectedWidth <= MaxDimension &&
               expectedHeight <= MaxDimension &&
               expectedWidth * expectedHeight
                   <= MaxPixels;
    }

    // ------------------------------------------------
    // Validate preprocessing configuration.
    // ------------------------------------------------

    private static void ValidateOptions(
        ImagePreprocessingOptions options)
    {
        if (!double.IsFinite(
                options.BrightnessAdjustment) ||
            options.BrightnessAdjustment <
                MinBrightnessAdjustment ||
            options.BrightnessAdjustment >
                MaxBrightnessAdjustment)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.BrightnessAdjustment),
                "Brightness adjustment must be between -30 and 30.");
        }

        // Only validate adaptive threshold settings when enabled.
        if (options.ApplyAdaptiveThreshold)
        {
            AdaptiveThresholding.ValidateOptions(
                options.AdaptiveThresholdWindowSize,
                options.AdaptiveThresholdConstant);
        }
    }

    // ------------------------------------------------
    // Validate image dimensions and pixel limits.
    // ------------------------------------------------

    private static void ValidateDimensions(
        int width,
        int height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new InvalidDataException(
                "Document image has invalid dimensions.");
        }

        if (width > MaxDimension ||
            height > MaxDimension)
        {
            throw new InvalidDataException(
                "Document image dimensions exceed the allowed limit.");
        }

        if ((long)width * height > MaxPixels)
        {
            throw new InvalidDataException(
                "The document image contains too many pixels.");
        }
    }
}
