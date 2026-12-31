
using AINotes.DTOs;
using System.Text.Json;

namespace AINotes.Validators;

public class UpdateClinicalNoteRequestValidator
{
    private static readonly string[] RequiredSections =
    {
        "Chief Complaint",
        "HPI",
        "ROS",
        "Medications",
        "Vitals",
        "Physical Examination",
        "Assessment",
        "Plan"
    };

    public List<string> Validate(UpdateClinicalNoteRequestDto request)
    {
        var errors = new List<string>();

        if (request == null)
        {
            errors.Add("Update note request is required.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(request.NoteContent))
        {
            errors.Add("Note content is required.");
        }
        else
        {
            try
            {
                using var document = JsonDocument.Parse(request.NoteContent);

                if (document.RootElement.ValueKind != JsonValueKind.Object)
                {
                    errors.Add("Note content must be a JSON object.");
                }
                else
                {
                    var receivedSections = new HashSet<string>(
                        StringComparer.OrdinalIgnoreCase);

                    foreach (var property in document.RootElement.EnumerateObject())
                    {
                        if (!receivedSections.Add(property.Name))
                        {
                            errors.Add(
                                $"Duplicate section '{property.Name}' is not allowed.");
                            continue;
                        }

                        if (!RequiredSections.Contains(
                            property.Name,
                            StringComparer.OrdinalIgnoreCase))
                        {
                            errors.Add(
                                $"Invalid section '{property.Name}'.");
                        }
                    }

                    foreach (var section in RequiredSections)
                    {
                        if (!receivedSections.Contains(section))
                        {
                            errors.Add(
                                $"Required section '{section}' is missing.");
                        }
                    }
                }
            }
            catch (JsonException)
            {
                errors.Add("Note content must contain valid JSON.");
            }
        }

        if (request.ChangeReason?.Length > 500)
        {
            errors.Add("Change reason cannot exceed 500 characters.");
        }

        return errors;
    }
}
