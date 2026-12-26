namespace AudioTranscription.Repositories;

public sealed class AudioTranscriptionRepository : IAudioTranscriptionRepository
{
    public Task UploadAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task FinishEncounterAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task GetAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task DeleteAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task GetTranscriptAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
