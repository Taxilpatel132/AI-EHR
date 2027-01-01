
using ImageMagick;

namespace AI.EHR.Documents.Infrastructure.Processing.Imaging;

public static class AdaptiveThresholding
{
    public const int DefaultWindowSize = 31;

    public const double DefaultThresholdConstant = 10;

    private const int MinWindowSize = 3;

    private const int MaxWindowSize = 101;

    private const double MinThresholdConstant = 1;

    private const double MaxThresholdConstant = 30;

    public static void Apply(
        MagickImage image,
        int windowSize = DefaultWindowSize,
        double thresholdConstant = DefaultThresholdConstant,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(image);

        cancellationToken.ThrowIfCancellationRequested();

        // Validate the local thresholding configuration.
        ValidateOptions(
            windowSize,
            thresholdConstant);

        // Ensure the image is large enough.
        if (image.Width < MinWindowSize ||
            image.Height < MinWindowSize)
        {
            throw new InvalidDataException(
                "The image is too small for adaptive thresholding.");
        }

        // Reduce the window size for smaller images.
        int effectiveWindowSize = Math.Min(
            windowSize,
            (int)Math.Min(
                image.Width,
                image.Height));

        // The neighborhood must have a central pixel.
        if (effectiveWindowSize % 2 == 0)
        {
            effectiveWindowSize--;
        }

        // Standardize the color space.
        image.ColorSpace = ColorSpace.sRGB;

        // Composite transparent areas onto white.
        if (image.HasAlpha)
        {
            image.BackgroundColor =
                MagickColors.White;

            image.Alpha(AlphaAction.Remove);
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Convert the working image to grayscale.
        image.ColorSpace = ColorSpace.Gray;

        cancellationToken.ThrowIfCancellationRequested();

        // Apply local adaptive thresholding.
        // A negative bias subtracts the constant
        // from the local neighborhood mean.
        image.AdaptiveThreshold(
            (uint)effectiveWindowSize,
            (uint)effectiveWindowSize,
            -thresholdConstant);

        cancellationToken.ThrowIfCancellationRequested();
    }

    public static void ValidateOptions(
        int windowSize,
        double thresholdConstant)
    {
        if (windowSize < MinWindowSize ||
            windowSize > MaxWindowSize ||
            windowSize % 2 == 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(windowSize),
                "Adaptive threshold window size must be an odd number between 3 and 101.");
        }

        if (!double.IsFinite(thresholdConstant) ||
            thresholdConstant < MinThresholdConstant ||
            thresholdConstant > MaxThresholdConstant)
        {
            throw new ArgumentOutOfRangeException(
                nameof(thresholdConstant),
                "Adaptive threshold constant must be between 1 and 30.");
        }
    }
}
