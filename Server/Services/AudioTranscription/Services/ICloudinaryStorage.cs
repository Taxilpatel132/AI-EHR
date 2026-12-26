namespace AudioTranscription.Services;

public interface ICloudinaryStorage
{
    Task<string> UploadAsync(Stream content, string fileName, CancellationToken cancellationToken);
    Task DeleteAsync(string storageKey, CancellationToken cancellationToken);
}
