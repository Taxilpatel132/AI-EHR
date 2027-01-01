namespace AI.EHR.Documents.Domain.Enums;

public enum DocumentQualityIssue
{
    LowResolution = 1,

    TooDark = 2,

    PotentialOverexposure = 3,

    LowContrast = 4,

    PotentialBlur = 5,

    NearlyUniformImage = 6
}