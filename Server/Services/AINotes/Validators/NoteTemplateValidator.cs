
using AINotes.Models;
using System.Text.Json;

namespace AINotes.Validators;

public class NoteTemplateValidator
{
    public List<string> Validate(NoteTemplate template)
    {
        var errors = new List<string>();

        // Validate TemplateName
        if (string.IsNullOrWhiteSpace(template.TemplateName))
        {
            errors.Add("Template name is required.");
        }
        else if (template.TemplateName.Length > 150)
        {
            errors.Add("Template name cannot exceed 150 characters.");
        }

        // Validate TemplateVersion
        if (template.TemplateVersion <= 0)
        {
            errors.Add("Template version must be greater than zero.");
        }

        // Validate TemplateDescription
        if (template.TemplateDescription?.Length > 500)
        {
            errors.Add("Template description cannot exceed 500 characters.");
        }

        // Validate TemplateSchema
        ValidateJsonObject(
            template.TemplateSchema,
            "Template schema",
            errors);

        // Validate TemplateMapping
        ValidateJsonObject(
            template.TemplateMapping,
            "Template mapping",
            errors);

        return errors;
    }

    private void ValidateJsonObject(
        string json,
        string fieldName,
        List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            errors.Add($"{fieldName} is required.");
            return;
        }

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
