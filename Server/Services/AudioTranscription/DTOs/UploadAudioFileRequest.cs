namespace AudioTranscription.DTOs;

/// <summary>Metadata and audio file supplied when uploading an encounter recording.</summary>
public sealed record UploadAudioFileRequest(
    IFormFile Audio,
    Guid EncounterId,
    decimal DurationSeconds,
    DateTimeOffset ConsentAt);
