namespace AudioTranscription.DTOs;

/// <summary>Audio recording metadata stored for an encounter.</summary>
public sealed record AudioFileResponse(
    Guid Id,
    Guid EncounterId,
    string StorageKey,
    string FileName,
    string Format,
    long FileSizeBytes,
    decimal DurationSeconds,
    bool ConsentGiven,
    DateTimeOffset? ConsentAt,
    DateTimeOffset CreatedAt);
