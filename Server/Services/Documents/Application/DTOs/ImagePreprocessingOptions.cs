namespace AI.EHR.Documents.Application.DTOs;

public sealed record ImagePreprocessingOptions(
    bool ConvertToGrayscale = false,
    bool EnhanceContrast = false,
    double BrightnessAdjustment = 0,
    bool ReduceNoise = false,
    bool CorrectSkew = false,
    bool ApplyAdaptiveThreshold = false,
    int AdaptiveThresholdWindowSize = 31,
    double AdaptiveThresholdConstant = 10
);