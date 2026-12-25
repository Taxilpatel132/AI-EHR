
using AINotes.DTOs;
using System.Text.Json;

namespace AINotes.Validators;

public class ReviewChartEntryRequestValidator
{
    public List<string> Validate(ReviewChartEntryRequestDto request)
    {
        var errors = new List<string>();

        // Validate ReviewStatus
        if (string.IsNullOrWhiteSpace(request.ReviewStatus))
        {
            errors.Add("Review status is required.");
        }
        else if (
            request.ReviewStatus != "Accepted" &&
            request.ReviewStatus != "Rejected")
        {
            errors.Add("Review status must be Accepted or Rejected.");
        }

        // Validate EditedData if provided
        if (!string.IsNullOrWhiteSpace(request.EditedData))
        {
            try
            {
                using var document = JsonDocument.Parse(request.EditedData);
            }
            catch (JsonException)
            {
                errors.Add("EditedData must contain valid JSON.");
            }
        }

        return errors;
    }
}
