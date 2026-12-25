using AI.EHR.Documents.Application.DTOs;
using AI.EHR.Documents.Application.Interfaces;
using AI.EHR.Documents.Application.Validators;
using AI.EHR.Documents.Models;
using Microsoft.AspNetCore.Mvc;

namespace AI.EHR.Documents.Controllers;

[ApiController]
[Route("api/documents")]
public class DocumentController : ControllerBase
{
    private readonly IDocumentUploadService _uploadService;

    private readonly IWebHostEnvironment _environment;

    private readonly ILogger<DocumentController> _logger;

    private const long MaxRequestSize =
        DocumentFileValidator.MaxFileSize
        + (1024 * 1024);

    public DocumentController(
        IDocumentUploadService uploadService,
        IWebHostEnvironment environment,
        ILogger<DocumentController> logger)
    {
        _uploadService = uploadService;
        _environment = environment;
        _logger = logger;
    }

    // Health check endpoint
    [HttpGet("health")]
    public IActionResult Index()
    {
        return Ok(new
        {
            Module = "Documents",
            Service = "Document Service",
            Status = "Reachable"
        });
    }

    // Upload document endpoint
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(
    typeof(DocumentUploadResponseDto),
    StatusCodes.Status201Created)]

    [ProducesResponseType(
    StatusCodes.Status400BadRequest)]

    [ProducesResponseType(
    StatusCodes.Status403Forbidden)]

    [ProducesResponseType(
    StatusCodes.Status413PayloadTooLarge)]

    [ProducesResponseType(
    StatusCodes.Status415UnsupportedMediaType)]

    [ProducesResponseType(
    StatusCodes.Status500InternalServerError)]
    [RequestSizeLimit(MaxRequestSize)]
    [RequestFormLimits(
        MultipartBodyLengthLimit = MaxRequestSize)]
    public async Task<IActionResult> Upload(
        [FromForm] DocumentUploadForm form,
        CancellationToken cancellationToken)
    {
        // Temporary restriction for local development
        if (!_environment.IsDevelopment())
        {
            return StatusCode(
                StatusCodes.Status403Forbidden);
        }

        if (form.File.Length == 0)
        {
            return BadRequest(new
            {
                message = "The uploaded file is empty."
            });
        }

        if (form.File.Length >
            DocumentFileValidator.MaxFileSize)
        {
            return StatusCode(
                StatusCodes.Status413PayloadTooLarge,
                new
                {
                    message = "File size cannot exceed 20 MB."
                });
        }

        var request = new DocumentUploadRequestDto
        {
            OriginalFileName = form.File.FileName,

            Source = form.Source!.Value,

            // Temporary synthetic identity
            UploadedBy = "DEV-TEST-USER",

            RequestedType = form.RequestedType,

            RequestedPatientId =
                form.RequestedPatientId,

            RequestedAppointmentId =
                form.RequestedAppointmentId,

            IntakeSessionId =
                form.IntakeSessionId
        };

        try
        {
            await using var stream =
                form.File.OpenReadStream();

            var response =
                await _uploadService.UploadAsync(
                    request,
                    stream,
                    cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Document upload failed.");

            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new
                {
                    message = "Document upload failed."
                });
        }
    }
}