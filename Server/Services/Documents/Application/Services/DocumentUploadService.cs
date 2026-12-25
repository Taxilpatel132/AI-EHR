using AI.EHR.Documents.Application.DTOs;
using AI.EHR.Documents.Application.Interfaces;
using AI.EHR.Documents.Application.Validators;
using AI.EHR.Documents.Domain.Entities;

namespace AI.EHR.Documents.Application.Services;

public sealed class DocumentUploadService
    : IDocumentUploadService
{
    private readonly IDocumentFileStorage _storage;

    private readonly IDocumentRepository _repository;

    private readonly DocumentFileValidator _validator;

    private readonly ILogger<DocumentUploadService> _logger;

    public DocumentUploadService(
        IDocumentFileStorage storage,
        IDocumentRepository repository,
        DocumentFileValidator validator,
        ILogger<DocumentUploadService> logger)
    {
        _storage = storage;
        _repository = repository;
        _validator = validator;
        _logger = logger;
    }

    public async Task<DocumentUploadResponseDto> UploadAsync(
        DocumentUploadRequestDto request,
        Stream content,
        CancellationToken cancellationToken = default)
    {
        // 1. Extract and validate the original filename
        string fileName = Path.GetFileName(
            request.OriginalFileName.Replace('\\', '/'));

        ValidateRequest(request, fileName);

        // 2. Validate the document content
        var validation = await _validator.ValidateAsync(
            content,
            fileName,
            cancellationToken);

        long fileSize = content.Length;

        // 3. Save the physical file
        string storageKey = await _storage.SaveAsync(
            content,
            validation.Extension,
            cancellationToken);

        Document document;

        try
        {
            // 4. Create the domain entity
            document = new Document(
                originalFileName: fileName,
                contentType: validation.ContentType,
                storageKey: storageKey,
                fileSizeBytes: fileSize,
                source: request.Source,
                uploadedBy: request.UploadedBy,
                requestedType: request.RequestedType,
                requestedPatientId: request.RequestedPatientId,
                requestedAppointmentId: request.RequestedAppointmentId,
                intakeSessionId: request.IntakeSessionId
            );

            // 5. Save metadata in SQL Server
            await _repository.AddAsync(
                document,
                cancellationToken);
        }
        catch
        {
            // Compensating cleanup if persistence fails
            try
            {
                await _storage.DeleteAsync(
                    storageKey,
                    CancellationToken.None);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to clean up document {StorageKey}",
                    storageKey);
            }

            throw;
        }

        // 6. Return upload response
        return DocumentUploadResponseDto.FromEntity(document);
    }

    private static void ValidateRequest(
        DocumentUploadRequestDto request,
        string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName) ||
            fileName.Length > 255 ||
            fileName.Any(char.IsControl))
        {
            throw new InvalidDataException(
                "Invalid document filename.");
        }

        if (string.IsNullOrWhiteSpace(request.UploadedBy) ||
            request.UploadedBy.Length > 100)
        {
            throw new InvalidDataException(
                "Invalid uploader identity.");
        }

        if (!Enum.IsDefined(request.Source))
        {
            throw new InvalidDataException(
                "Invalid document source.");
        }

        if (request.RequestedType.HasValue &&
            !Enum.IsDefined(request.RequestedType.Value))
        {
            throw new InvalidDataException(
                "Invalid requested document type.");
        }

        if (request.RequestedPatientId?.Length > 100 ||
            request.RequestedAppointmentId?.Length > 100 ||
            request.IntakeSessionId?.Length > 100)
        {
            throw new InvalidDataException(
                "Context identifiers cannot exceed 100 characters.");
        }
    }
}