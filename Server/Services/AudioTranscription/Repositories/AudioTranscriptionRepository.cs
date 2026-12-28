using AudioTranscription.Models;
using Microsoft.EntityFrameworkCore;

namespace AudioTranscription.Repositories;

public sealed class AudioTranscriptionRepository(
    AudioTranscriptionDbContext dbContext) : IAudioTranscriptionRepository
{
    public Task<UploadSignatureResponse> GetUploadSignatureAsync(Guid encounterId) =>
        throw new NotImplementedException();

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
