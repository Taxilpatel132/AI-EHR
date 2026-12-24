
namespace AINotes.DTOs;

public class TranscriptResponseDto
{
    public string EncounterId { get; set; } = string.Empty;

    public List<TranscriptSegmentDto> Segments { get; set; }
        = new();
}

public class TranscriptSegmentDto
{
    public string SegmentId { get; set; } = string.Empty;

    public int StartMs { get; set; }

    public int EndMs { get; set; }

    public string Speaker { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;
}
