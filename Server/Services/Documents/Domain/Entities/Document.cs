using AI.EHR.Documents.Domain.Enums;

namespace AI.EHR.Documents.Domain.Entities;

public class Document
{
    public Guid Id { get; private set; }

    public string OriginalFileName { get; private set; }
        = string.Empty;

    public string ContentType { get; private set; }
        = string.Empty;

    public string StorageKey { get; private set; }
        = string.Empty;

    public long FileSizeBytes { get; private set; }

    public DocumentType? RequestedType { get; private set; }

    public DocumentType DetectedType { get; private set; }

    public DocumentStatus Status { get; private set; }

    public DocumentSource Source { get; private set; }

    public string? RequestedPatientId { get; private set; }

    public string? RequestedAppointmentId { get; private set; }

    public string? IntakeSessionId { get; private set; }

    public string UploadedBy { get; private set; }
        = string.Empty;

    public DateTimeOffset CreatedAtUtc { get; private set; }


    // Reserved for Entity Framework Core
    private Document()
    {
    }


    public Document(
        string originalFileName,
        string contentType,
        string storageKey,
        long fileSizeBytes,
        DocumentSource source,
        string uploadedBy,
        DocumentType? requestedType = null,
        string? requestedPatientId = null,
        string? requestedAppointmentId = null,
        string? intakeSessionId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            originalFileName);

        ArgumentException.ThrowIfNullOrWhiteSpace(
            contentType);

        ArgumentException.ThrowIfNullOrWhiteSpace(
            storageKey);

        ArgumentException.ThrowIfNullOrWhiteSpace(
            uploadedBy);

        if (fileSizeBytes <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(fileSizeBytes));
        }

        if (!Enum.IsDefined(source))
        {
            throw new ArgumentOutOfRangeException(
                nameof(source));
        }

        Id = Guid.NewGuid();

        OriginalFileName = originalFileName;
        ContentType = contentType;
        StorageKey = storageKey;
        FileSizeBytes = fileSizeBytes;

        Source = source;
        UploadedBy = uploadedBy;

        RequestedType = requestedType;

        DetectedType = DocumentType.Unknown;
        Status = DocumentStatus.Received;

        RequestedPatientId = requestedPatientId;
        RequestedAppointmentId = requestedAppointmentId;
        IntakeSessionId = intakeSessionId;

        CreatedAtUtc = DateTimeOffset.UtcNow;
    }
}