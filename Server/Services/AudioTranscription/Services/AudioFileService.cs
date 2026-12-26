using AudioTranscription.DTOs;
using AudioTranscription.Models;
using Microsoft.EntityFrameworkCore;

namespace AudioTranscription.Services;

public sealed class AudioFileService(
    AudioTranscriptionDbContext db,
    ICloudinaryStorage storage,
    ILogger<AudioFileService> logger) : IAudioFileService
{
    private const long MaxFileSizeBytes = 100 * 1024 * 1024;
    private static readonly IReadOnlyDictionary<string, string> SupportedFormats =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            [".wav"] = "WAV",
            [".mp3"] = "MP3",
            [".m4a"] = "M4A",
            [".webm"] = "WebM"
        };

    public async Task<AudioFileResponse> UploadAsync(
        UploadAudioFileRequest request,
        CancellationToken cancellationToken)
    {
        var fileName = Path.GetFileName(request.Audio.FileName);
        var extension = Path.GetExtension(fileName);

        if (request.EncounterId == Guid.Empty)
            throw new ArgumentException("EncounterId must be a valid identifier.");
        if (request.Audio.Length is <= 0 or > MaxFileSizeBytes)
            throw new ArgumentException("Audio file must be between 1 byte and 100 MB.");
        if (string.IsNullOrWhiteSpace(fileName) || fileName.Length > 255)
            throw new ArgumentException("Audio filename must be between 1 and 255 characters.");
        if (!SupportedFormats.TryGetValue(extension, out var format))
            throw new ArgumentException("Audio format must be WAV, MP3, M4A, or WebM.");
        if (request.DurationSeconds is <= 0 or > 99999999.99m ||
            request.DurationSeconds != decimal.Round(request.DurationSeconds, 2))
            throw new ArgumentException("DurationSeconds must be positive and have at most two decimal places.");
        if (request.ConsentAt == default || request.ConsentAt > DateTimeOffset.UtcNow)
            throw new ArgumentException("ConsentAt must be valid and cannot be in the future.");

        string storageKey;
        await using (var stream = request.Audio.OpenReadStream())
        {
            storageKey = await storage.UploadAsync(stream, fileName, cancellationToken);
        }

        var audioFile = new AudioFile
        {
            Id = Guid.NewGuid(),
            EncounterId = request.EncounterId,
            StorageKey = storageKey,
            FileName = fileName,
            Format = format,
            FileSizeBytes = request.Audio.Length,
            DurationSeconds = request.DurationSeconds,
            ConsentGiven = true,
            ConsentAt = request.ConsentAt.UtcDateTime,
            CreatedAt = DateTime.UtcNow
        };

        db.AudioFiles.Add(audioFile);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception) when (
            exception is DbUpdateException or OperationCanceledException)
        {
            try
            {
                await storage.DeleteAsync(storageKey, CancellationToken.None);
            }
            catch (Exception cleanupException) when (
                cleanupException is HttpRequestException or OperationCanceledException)
            {
                logger.LogError(
                    cleanupException,
                    "Could not remove Cloudinary asset {StorageKey} after database save failed.",
                    storageKey);
            }

            throw;
        }

        return ToResponse(audioFile);
    }

    public async Task<AudioFileResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var audioFile = await db.AudioFiles
            .AsNoTracking()
            .SingleOrDefaultAsync(file => file.Id == id, cancellationToken);

        return audioFile is null ? null : ToResponse(audioFile);
    }

    private static AudioFileResponse ToResponse(AudioFile file) =>
        new(
            file.Id,
            file.EncounterId,
            file.StorageKey,
            file.FileName,
            file.Format,
            file.FileSizeBytes,
            file.DurationSeconds,
            file.ConsentGiven,
            file.ConsentAt is null
                ? null
                : new DateTimeOffset(DateTime.SpecifyKind(file.ConsentAt.Value, DateTimeKind.Utc)),
            new DateTimeOffset(DateTime.SpecifyKind(file.CreatedAt, DateTimeKind.Utc)));
}
