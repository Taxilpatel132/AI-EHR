
using AINotes.DTOs;

namespace AINotes.Validators;

public class TranscriptResponseValidator
{
    public List<string> Validate(TranscriptResponseDto transcript)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(transcript.EncounterId))
        {
            errors.Add("Encounter ID is required.");
        }

        if (transcript.Segments == null || transcript.Segments.Count == 0)
        {
            errors.Add("Transcript must contain at least one segment.");
            return errors;
        }

        foreach (var segment in transcript.Segments)
        {
            if (string.IsNullOrWhiteSpace(segment.SegmentId))
            {
                errors.Add("Every segment must have a segment ID.");
            }

            if (segment.StartMs < 0 || segment.EndMs < 0)
            {
                errors.Add("Transcript timestamps cannot be negative.");
            }

            if (segment.EndMs < segment.StartMs)
            {
                errors.Add("Segment end time cannot be earlier than start time.");
            }

            if (string.IsNullOrWhiteSpace(segment.Speaker))
            {
                errors.Add("Speaker information is required.");
            }

            if (string.IsNullOrWhiteSpace(segment.Text))
            {
                errors.Add("Transcript segment text cannot be empty.");
            }
        }

        return errors;
    }
}
