using AudioTranscription.Repositories;

namespace AudioTranscription.Services;

public sealed class ScribeService(IAudioTranscriptionRepository repository) : IScribeService
{
    public Task UploadAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        repository.UploadAudioAsync(encounterId, cancellationToken);

    public Task FinishEncounterAsync(Guid encounterId, CancellationToken cancellationToken) =>
        repository.FinishEncounterAsync(encounterId, cancellationToken);

    public Task GetAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        repository.GetAudioAsync(encounterId, cancellationToken);

    public Task DeleteAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        repository.DeleteAudioAsync(encounterId, cancellationToken);

    public Task GetTranscriptAsync(Guid encounterId, CancellationToken cancellationToken) =>
        repository.GetTranscriptAsync(encounterId, cancellationToken);
}
