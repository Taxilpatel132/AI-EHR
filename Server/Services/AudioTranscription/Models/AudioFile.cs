namespace AudioTranscription.Models;

public sealed class AudioFile
{
    public Guid Id { get; set; }
    public Guid EncounterId { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string Format { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public decimal DurationSeconds { get; set; }
    public bool ConsentGiven { get; set; }
    public DateTime? ConsentAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
