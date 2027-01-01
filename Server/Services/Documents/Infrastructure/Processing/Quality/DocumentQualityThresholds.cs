namespace AI.EHR.Documents.Infrastructure.Processing.Quality;

public sealed class DocumentQualityThresholds
{
    public const string SectionName =
        "DocumentQuality";

    public int MinShortSidePixels { get; set; }
        = 600;

    public double MinBrightness { get; set; }
        = 45.0;

    public double MaxBrightness { get; set; }
        = 250.0;

    public double MinContrast { get; set; }
        = 12.0;

    public double MinSharpness { get; set; }
        = 35.0;

    public double UniformImageMaxContrast { get; set; }
        = 2.0;

    public double UniformImageMaxSharpness { get; set; }
        = 2.0;

    public bool IsValid()
    {
        return
            MinShortSidePixels > 0 &&
            MinShortSidePixels <= 10000 &&

            double.IsFinite(MinBrightness) &&
            double.IsFinite(MaxBrightness) &&

            MinBrightness >= 0 &&
            MaxBrightness <= 255 &&
            MinBrightness < MaxBrightness &&

            double.IsFinite(MinContrast) &&
            MinContrast > 0 &&
            MinContrast <= 127.5 &&

            double.IsFinite(MinSharpness) &&
            MinSharpness > 0 &&

            double.IsFinite(UniformImageMaxContrast) &&
            UniformImageMaxContrast > 0 &&
            UniformImageMaxContrast <= MinContrast &&

            double.IsFinite(UniformImageMaxSharpness) &&
            UniformImageMaxSharpness > 0 &&
            UniformImageMaxSharpness <= MinSharpness;
    }
}