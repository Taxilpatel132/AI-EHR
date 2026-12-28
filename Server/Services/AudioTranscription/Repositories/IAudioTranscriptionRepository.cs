using AudioTranscription.Models;

namespace AudioTranscription.Repositories;

public interface IAudioTranscriptionRepository
{
    Task<UploadSignatureResponse> GetUploadSignatureAsync(Guid encounterId);
    Task UploadAudioAsync(Guid encounterId, AudioUploadRequest request, CancellationToken cancellationToken);
    Task FinishEncounterAsync(Guid encounterId, CancellationToken cancellationToken);
    Task GetAudioAsync(Guid encounterId, CancellationToken cancellationToken);
    Task DeleteAudioAsync(Guid encounterId, CancellationToken cancellationToken);
    Task GetTranscriptAsync(Guid encounterId, CancellationToken cancellationToken);
}
