namespace AI.EHR.Documents.Application.DTOs;

public sealed record PdfTextPageDto(
    int PageNumber,
    string Text,
    int CharacterCount,
    bool HasEmbeddedText
);