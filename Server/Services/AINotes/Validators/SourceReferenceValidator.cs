
using AINotes.Models;

namespace AINotes.Validators;

public class SourceReferenceValidator
{
    public List<string> Validate(SourceReference reference)
    {
        var errors = new List<string>();

        if (reference == null)
        {
            errors.Add("Source reference is required.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(reference.FactId))
        {
            errors.Add("Fact ID is required.");
        }

        if (string.IsNullOrWhiteSpace(reference.SectionName))
        {
            errors.Add("Section name is required.");
        }
        else if (reference.SectionName.Length > 100)
        {
            errors.Add("Section name cannot exceed 100 characters.");
        }

        if (string.IsNullOrWhiteSpace(reference.FactText))
        {
            errors.Add("Fact text is required.");
        }

        if (reference.SourceType != "Transcript" &&
            reference.SourceType != "Chart")
        {
            errors.Add("Source type must be Transcript or Chart.");
        }

        if (reference.Confidence.HasValue &&
            (reference.Confidence.Value < 0 ||
             reference.Confidence.Value > 1))
        {
            errors.Add("Confidence must be between 0 and 1.");
        }

        if (reference.StartMs < 0 || reference.EndMs < 0)
        {
            errors.Add("Source timestamps cannot be negative.");
        }

        if (reference.StartMs.HasValue &&
            reference.EndMs.HasValue &&
            reference.EndMs < reference.StartMs)
        {
            errors.Add("End time cannot be earlier than start time.");
        }

        if (reference.SourceType == "Transcript")
        {
            if (string.IsNullOrWhiteSpace(reference.TranscriptSegmentId))
            {
                errors.Add(
                    "Transcript segment ID is required for transcript sources.");
            }

            if (string.IsNullOrWhiteSpace(reference.Speaker))
            {
                errors.Add("Speaker is required for transcript sources.");
            }
        }

        if (reference.SourceType == "Chart" &&
            string.IsNullOrWhiteSpace(reference.SourceRecordId))
        {
            errors.Add("Source record ID is required for chart sources.");
        }

        return errors;
    }
}
