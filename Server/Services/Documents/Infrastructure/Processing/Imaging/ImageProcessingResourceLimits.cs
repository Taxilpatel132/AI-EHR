using ImageMagick;

namespace AI.EHR.Documents.Infrastructure.Processing.Imaging;

public static class ImageProcessingResourceLimits
{
    private const ulong MiB = 1024UL * 1024UL;

    private static readonly object SyncRoot = new();

    private static bool _configured;

    public static void Configure()
    {
        lock (SyncRoot)
        {
            if (_configured)
            {
                return;
            }

            // Limit native pixel-cache memory.
            ResourceLimits.Memory =
                Math.Min(ResourceLimits.Memory, 256UL * MiB);

            // Limit individual native memory requests.
            ResourceLimits.MaxMemoryRequest =
                Math.Min(
                    ResourceLimits.MaxMemoryRequest,
                    128UL * MiB);

            // Limit disk space used for pixel caching.
            ResourceLimits.Disk =
                Math.Min(ResourceLimits.Disk, 512UL * MiB);

            // Limit maximum image dimensions.
            ResourceLimits.Width =
                Math.Min(ResourceLimits.Width, 10000UL);

            ResourceLimits.Height =
                Math.Min(ResourceLimits.Height, 10000UL);

            // Limit native processing threads.
            ResourceLimits.Thread =
                Math.Min(ResourceLimits.Thread, 2UL);

            // Limit the number of images in a list.
            ResourceLimits.ListLength =
                Math.Min(ResourceLimits.ListLength, 16UL);

            // Limit embedded metadata profiles.
            ResourceLimits.MaxProfileSize =
                Math.Min(
                    ResourceLimits.MaxProfileSize,
                    8UL * MiB);

            _configured = true;
        }
    }
}