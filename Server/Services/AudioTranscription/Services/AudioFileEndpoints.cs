using System.Globalization;
using AudioTranscription.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AudioTranscription.Services;

public static class AudioFileEndpoints
{
    private const long MaxRequestSizeBytes = 101 * 1024 * 1024;

    public static IEndpointRouteBuilder MapAudioFileEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/audio-files", UploadAsync)
            .WithName("UploadAudioFile")
            .WithSummary("Upload an audio recording for an encounter")
            .WithDescription("Stores a consented WAV, MP3, M4A, or WebM recording in private Cloudinary storage.")
            .Produces<AudioFileResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithMetadata(new RequestSizeLimitAttribute(MaxRequestSizeBytes));

        endpoints.MapGet("/api/audio-files/{id:guid}", GetByIdAsync)
            .WithName("GetAudioFile")
            .WithSummary("Get audio recording metadata")
            .Produces<AudioFileResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return endpoints;
    }

    private static async Task<Results<Created<AudioFileResponse>, BadRequest<ProblemDetails>>> UploadAsync(
        HttpRequest httpRequest,
        IAudioFileService audioFileService,
        CancellationToken cancellationToken)
    {
        if (!httpRequest.HasFormContentType)
            return BadRequest("A multipart/form-data request is required.");

        var form = await httpRequest.ReadFormAsync(cancellationToken);
        var audio = form.Files.GetFile("audio");
        if (audio is null || form.Files.Count != 1)
            return BadRequest("Provide exactly one audio file in the 'audio' field.");
        if (!Guid.TryParse(form["encounterId"], out var encounterId))
            return BadRequest("encounterId must be a valid GUID.");
        if (!decimal.TryParse(
                form["durationSeconds"],
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var durationSeconds))
            return BadRequest("durationSeconds must be a valid decimal number.");
        if (!bool.TryParse(form["consentGiven"], out var consentGiven) || !consentGiven)
            return BadRequest("Consent must be given before uploading audio.");
        if (!DateTimeOffset.TryParse(
                form["consentAt"],
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out var consentAt))
            return BadRequest("consentAt must be a valid ISO 8601 timestamp.");

        try
        {
            var response = await audioFileService.UploadAsync(
                new UploadAudioFileRequest(audio, encounterId, durationSeconds, consentAt),
                cancellationToken);
            return TypedResults.Created($"/api/audio-files/{response.Id}", response);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    private static async Task<Results<Ok<AudioFileResponse>, NotFound<ProblemDetails>>> GetByIdAsync(
        Guid id,
        IAudioFileService audioFileService,
        CancellationToken cancellationToken)
    {
        var response = await audioFileService.GetByIdAsync(id, cancellationToken);
        return response is null
            ? TypedResults.NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Audio file not found."
            })
            : TypedResults.Ok(response);
    }

    private static BadRequest<ProblemDetails> BadRequest(string detail) =>
        TypedResults.BadRequest(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Invalid audio upload.",
            Detail = detail
        });
}
