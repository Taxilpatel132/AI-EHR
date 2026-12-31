
using System.Text.Json.Serialization;

namespace AINotes.DTOs;

public class TranscriptResponseDto
{
    public string EncounterId { get; set; } = string.Empty;

    public string PatientId { get; set; } = string.Empty;

    public string Language { get; set; } = string.Empty;

    public int DurationSec { get; set; }

    public List<TranscriptSegmentDto> Segments { get; set; }
        = new();
}

public class TranscriptSegmentDto
{
    [JsonPropertyName("id")]
    public string SegmentId { get; set; } = string.Empty;

    public int StartMs { get; set; }

    public int EndMs { get; set; }

    public string Speaker { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public double Confidence { get; set; }
}
