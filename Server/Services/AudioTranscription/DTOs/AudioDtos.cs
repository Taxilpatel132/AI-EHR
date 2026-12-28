namespace AudioTranscription;

public sealed record UploadSignatureResponse(
    string Signature,
    long Timestamp,
    string ApiKey,
    string CloudName
);

public sealed record AudioUploadRequest(
    string StorageKey,
    string FileName,
    string Format,
    long FileSizeBytes,
    decimal DurationSeconds
);
