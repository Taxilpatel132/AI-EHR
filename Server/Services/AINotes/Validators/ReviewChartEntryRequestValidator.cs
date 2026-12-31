
using AINotes.DTOs;
using System.Text.Json;

namespace AINotes.Validators;

public class ReviewChartEntryRequestValidator
{
    public List<string> Validate(ReviewChartEntryRequestDto request)
    {
        var errors = new List<string>();

        if (request == null)
        {
            errors.Add("Review request is required.");
            return errors;
        }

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

                if (document.RootElement.ValueKind != JsonValueKind.Object)
                {
                    errors.Add("EditedData must be a JSON object.");
                }
            }
            catch (JsonException)
            {
                errors.Add("EditedData must contain valid JSON.");
            }
        }

        return errors;
    }
}
