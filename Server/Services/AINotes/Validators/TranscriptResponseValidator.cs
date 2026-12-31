
using AINotes.DTOs;

namespace AINotes.Validators;

public class TranscriptResponseValidator
{
    public List<string> Validate(TranscriptResponseDto transcript)
    {
        var errors = new List<string>();

        // Validate encounter information
        if (string.IsNullOrWhiteSpace(transcript.EncounterId))
        {
            errors.Add("Encounter ID is required.");
        }

        if (string.IsNullOrWhiteSpace(transcript.PatientId))
        {
            errors.Add("Patient ID is required.");
        }

        if (string.IsNullOrWhiteSpace(transcript.Language))
        {
            errors.Add("Transcript language is required.");
        }

        if (transcript.DurationSec <= 0)
        {
            errors.Add("Transcript duration must be greater than zero.");
        }

        // Validate transcript segments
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

            if (segment.EndMs > transcript.DurationSec * 1000L)
            {
                errors.Add("Segment end time cannot exceed transcript duration.");
            }

            if (string.IsNullOrWhiteSpace(segment.Speaker))
            {
                errors.Add("Speaker information is required.");
            }

            if (string.IsNullOrWhiteSpace(segment.Text))
            {
                errors.Add("Transcript segment text cannot be empty.");
            }

            if (segment.Confidence < 0 || segment.Confidence > 1)
            {
                errors.Add("Segment confidence must be between 0 and 1.");
            }
        }

        return errors;
    }
}
