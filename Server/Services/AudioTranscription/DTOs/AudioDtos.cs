namespace AudioTranscription;

/// <summary>Cloudinary parameters used to upload an audio asset directly from a client.</summary>
public sealed record UploadSignatureResponse(
    string Signature,
    long Timestamp,
    string ApiKey,
    string CloudName
);

/// <summary>Metadata saved after an audio asset has been uploaded to Cloudinary.</summary>
public sealed record AudioUploadRequest(
    string StorageKey,
    string FileName,
    string Format,
    long FileSizeBytes,
    decimal DurationSeconds
);
