
using AINotes.DTOs;
using System.Text.Json;

namespace AINotes.Validators;

public class UpdateClinicalNoteRequestValidator
{
    public List<string> Validate(UpdateClinicalNoteRequestDto request)
    {
        var errors = new List<string>();

        // Validate NoteContent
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
                else if (!document.RootElement.EnumerateObject().Any())
                {
                    errors.Add("Note content must contain at least one section.");
                }
                else
                {
                    var sectionNames = new HashSet<string>(
                        StringComparer.OrdinalIgnoreCase);

                    foreach (var property in document.RootElement.EnumerateObject())
                    {
                        if (string.IsNullOrWhiteSpace(property.Name))
                        {
                            errors.Add("Section name cannot be empty.");
                        }
                        else if (property.Name.Length > 150)
                        {
                            errors.Add(
                                $"Section name '{property.Name}' cannot exceed 150 characters.");
                        }

                        if (!sectionNames.Add(property.Name))
                        {
                            errors.Add(
                                $"Duplicate section name '{property.Name}' is not allowed.");
                        }

                        if (property.Value.ValueKind != JsonValueKind.String &&
                            property.Value.ValueKind != JsonValueKind.Null &&
                            property.Value.ValueKind != JsonValueKind.Object &&
                            property.Value.ValueKind != JsonValueKind.Array &&
                            property.Value.ValueKind != JsonValueKind.Number &&
                            property.Value.ValueKind != JsonValueKind.True &&
                            property.Value.ValueKind != JsonValueKind.False)
                        {
                            errors.Add(
                                $"Section '{property.Name}' contains an invalid value.");
                        }
                    }
                }
            }
            catch (JsonException)
            {
                errors.Add("Note content must contain valid JSON.");
            }
        }

        // Validate ChangeReason
        if (request.ChangeReason?.Length > 500)
        {
            errors.Add("Change reason cannot exceed 500 characters.");
        }

        return errors;
    }
}
