using AudioTranscription.Models;
using CloudinaryDotNet;

namespace AudioTranscription.Repositories;

public sealed class AudioTranscriptionRepository(
    AudioTranscriptionDbContext dbContext,
    IConfiguration configuration) : IAudioTranscriptionRepository
{
    private readonly Cloudinary _cloudinary = new(configuration["CLOUDINARY_URL"]
        ?? throw new InvalidOperationException("CLOUDINARY_URL must be set."));

    public Task<UploadSignatureResponse> GetUploadSignatureAsync(Guid encounterId)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var folder = $"encounters/{encounterId}";

        var parameters = new SortedDictionary<string, object>
        {
            { "timestamp", timestamp },
            { "folder", folder }
        };

        var signature = _cloudinary.Api.SignParameters(parameters);

        return Task.FromResult(new UploadSignatureResponse(
            Signature: signature,
            Timestamp: timestamp,
            ApiKey: _cloudinary.Api.Account.ApiKey,
            CloudName: _cloudinary.Api.Account.Cloud
        ));
    }

    public async Task UploadAudioAsync(Guid encounterId, AudioUploadRequest request, CancellationToken cancellationToken)
    {
        var audioFile = new AudioFile
        {
            EncounterId = encounterId,
            StorageKey = request.StorageKey,
            FileName = request.FileName,
            Format = request.Format,
            FileSizeBytes = request.FileSizeBytes,
            DurationSeconds = request.DurationSeconds,
            ConsentGiven = true,
            ConsentAt = DateTime.UtcNow
        };

        dbContext.AudioFiles.Add(audioFile);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task FinishEncounterAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task GetAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task DeleteAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task GetTranscriptAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
