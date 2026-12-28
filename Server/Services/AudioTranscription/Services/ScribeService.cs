using AudioTranscription.Models;
using AudioTranscription.Repositories;

namespace AudioTranscription.Services;

public sealed class ScribeService(IAudioTranscriptionRepository repository) : IScribeService
{
    public Task<UploadSignatureResponse> GetUploadSignatureAsync(Guid encounterId) =>
        repository.GetUploadSignatureAsync(encounterId);

    public Task UploadAudioAsync(Guid encounterId, AudioUploadRequest request, CancellationToken cancellationToken) =>
        repository.UploadAudioAsync(encounterId, request, cancellationToken);

    public Task FinishEncounterAsync(Guid encounterId, CancellationToken cancellationToken) =>
        repository.FinishEncounterAsync(encounterId, cancellationToken);

    public Task GetAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        repository.GetAudioAsync(encounterId, cancellationToken);

    public Task DeleteAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        repository.DeleteAudioAsync(encounterId, cancellationToken);

    public Task GetTranscriptAsync(Guid encounterId, CancellationToken cancellationToken) =>
        repository.GetTranscriptAsync(encounterId, cancellationToken);
}
