namespace AI.EHR.Documents.Application.DTOs;

public sealed record DocumentPageDto(
    int PageNumber,
    int Width,
    int Height,
    byte[] ImageBytes
);