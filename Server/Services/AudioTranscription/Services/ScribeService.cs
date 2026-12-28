using AudioTranscription.Models;
using AudioTranscription.Repositories;

namespace AudioTranscription.Services;

public sealed class ScribeService(IAudioTranscriptionRepository repository, CloudinaryService cloudinaryService) : IScribeService
{
    public UploadSignatureResponse GetUploadSignature(Guid encounterId) =>
        cloudinaryService.GetUploadSignature(encounterId);

    public Task UploadAudioAsync(Guid encounterId, AudioUploadRequest request, CancellationToken cancellationToken) =>
        repository.SaveAudioAsync(new AudioFile
        {
            EncounterId = encounterId,
            StorageKey = request.StorageKey,
            FileName = request.FileName,
            Format = request.Format,
            FileSizeBytes = request.FileSizeBytes,
            DurationSeconds = request.DurationSeconds,
            ConsentGiven = true,
            ConsentAt = DateTime.UtcNow
        }, cancellationToken);

    public Task FinishEncounterAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task GetAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task DeleteAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task GetTranscriptAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}