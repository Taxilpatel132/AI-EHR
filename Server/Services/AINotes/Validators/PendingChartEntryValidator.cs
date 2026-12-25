
using AINotes.Models;
using System.Text.Json;

namespace AINotes.Validators;

public class PendingChartEntryValidator
{
    public List<string> Validate(PendingChartEntry entry)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(entry.PatientId))
        {
            errors.Add("Patient ID is required.");
        }

        if (string.IsNullOrWhiteSpace(entry.EntryType))
        {
            errors.Add("Entry type is required.");
        }

        if (string.IsNullOrWhiteSpace(entry.EntryData))
        {
            errors.Add("Entry data is required.");
        }
        else
        {
            ValidateJson(entry.EntryData, "Entry data", errors);
        }

        if (!string.IsNullOrWhiteSpace(entry.EditedData))
        {
            ValidateJson(entry.EditedData, "Edited data", errors);
        }

        if (string.IsNullOrWhiteSpace(entry.SourceModule))
        {
            errors.Add("Source module is required.");
        }

        if (string.IsNullOrWhiteSpace(entry.SourceReference))
        {
            errors.Add("Source reference is required.");
        }

        if (string.IsNullOrWhiteSpace(entry.CreatedBy))
        {
            errors.Add("Created by is required.");
        }

        if (entry.Confidence.HasValue &&
            (entry.Confidence < 0 || entry.Confidence > 1))
        {
            errors.Add("Confidence must be between 0 and 1.");
        }

        if (entry.ReviewStatus != "Pending")
        {
            errors.Add("New chart entries must have Pending review status.");
        }

        return errors;
    }

    private void ValidateJson(
        string json,
        string fieldName,
        List<string> errors)
    {
        try
        {
            using var document = JsonDocument.Parse(json);

            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                errors.Add($"{fieldName} must be a JSON object.");
            }
        }
        catch (JsonException)
        {
            errors.Add($"{fieldName} must contain valid JSON.");
        }
    }
}
