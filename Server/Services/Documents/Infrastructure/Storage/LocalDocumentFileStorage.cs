using AI.EHR.Documents.Application.Interfaces;
using Microsoft.Extensions.Options;

namespace AI.EHR.Documents.Infrastructure.Storage;

public sealed class LocalDocumentFileStorage
    : IDocumentFileStorage
{
    private readonly string _rootPath;

    private readonly ILogger<LocalDocumentFileStorage> _logger;

    public LocalDocumentFileStorage(
        IOptions<DocumentStorageOptions> options,
        ILogger<LocalDocumentFileStorage> logger)
    {
        _logger = logger;

        var rootPath = options.Value.RootPath;

        if (string.IsNullOrWhiteSpace(rootPath) ||
            !Path.IsPathFullyQualified(rootPath))
        {
            throw new InvalidOperationException(
                "A valid absolute document storage path is required.");
        }

        _rootPath = Path.GetFullPath(rootPath);

        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveAsync(
        Stream content,
        string extension,
        CancellationToken cancellationToken = default)
    {
        extension = extension.ToLowerInvariant();

        if (extension is not
            (".jpg" or ".jpeg" or ".png" or ".heic" or ".pdf"))
        {
            throw new ArgumentException(
                "Unsupported file extension.",
                nameof(extension));
        }

        var storageKey =
            $"{Guid.NewGuid():N}{extension}";

        var filePath =
            Path.Combine(_rootPath, storageKey);

        bool fileCreated = false;

        try
        {
            await using var fileStream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                useAsync: true);

            fileCreated = true;

            await content.CopyToAsync(
                fileStream,
                cancellationToken);

            return storageKey;
        }
        catch
        {
            if (fileCreated)
            {
                try
                {
                    File.Delete(filePath);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Failed to clean up incomplete document {StorageKey}",
                        storageKey);
                }
            }

            throw;
        }
    }

    public Task DeleteAsync(
    string storageKey,
    CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var filePath =
            GetValidatedFilePath(storageKey);

        File.Delete(filePath);

        return Task.CompletedTask;
    }
    private string GetValidatedFilePath(string storageKey)
    {
        if (string.IsNullOrWhiteSpace(storageKey))
        {
            throw new ArgumentException(
                "Storage key is required.",
                nameof(storageKey));
        }

        var extension =
            Path.GetExtension(storageKey).ToLowerInvariant();

        var fileName =
            Path.GetFileNameWithoutExtension(storageKey);

        if (storageKey != Path.GetFileName(storageKey) ||

            !Guid.TryParseExact(fileName, "N", out _) ||

            extension is not
                (".jpg" or ".jpeg" or ".png" or ".heic" or ".pdf"))
        {
            throw new ArgumentException(
                "Invalid storage key.",
                nameof(storageKey));
        }

        return Path.Combine(_rootPath, storageKey);
    }
    public Task<Stream> OpenReadAsync(
    string storageKey,
    CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var filePath =
            GetValidatedFilePath(storageKey);

        Stream fileStream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            options: FileOptions.Asynchronous |
                     FileOptions.SequentialScan);

        return Task.FromResult(fileStream);
    }
}