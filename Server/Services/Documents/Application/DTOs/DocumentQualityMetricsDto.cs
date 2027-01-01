namespace AI.EHR.Documents.Application.DTOs;

public sealed record DocumentQualityMetricsDto(
    int PageNumber,
    int Width,
    int Height,
    long TotalPixels,
    int AnalysisWidth,
    int AnalysisHeight,
    double Brightness,
    double Contrast,
    double Sharpness
);