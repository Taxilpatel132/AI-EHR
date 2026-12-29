using System.ComponentModel.DataAnnotations;

namespace AudioTranscription.Models;

public sealed class TranscriptionJob
{
    public Guid Id { get; set; }
    public Guid AudioRecordingId { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = "Pending";

    public byte Progress { get; set; }

    [MaxLength(2000)]
    public string? ErrorMessage { get; set; }

    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
