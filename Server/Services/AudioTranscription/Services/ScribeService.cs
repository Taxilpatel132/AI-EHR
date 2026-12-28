using AudioTranscription.Models;
using AudioTranscription.Repositories;

namespace AudioTranscription.Services;

public sealed class ScribeService(IAudioTranscriptionRepository repository, CloudinaryService cloudinaryService) : IScribeService
{
    private readonly IAudioTranscriptionRepository _repository = repository;
    private readonly CloudinaryService _cloudinaryService = cloudinaryService;

    public Task<UploadSignatureResponse> GetUploadSignatureAsync(Guid encounterId) =>
        Task.FromResult(_cloudinaryService.GetUploadSignature(encounterId));

    public Task UploadAudioAsync(Guid encounterId, AudioUploadRequest request, CancellationToken cancellationToken) =>
        _repository.UploadAudioAsync(encounterId, request, cancellationToken);

    public Task FinishEncounterAsync(Guid encounterId, CancellationToken cancellationToken) =>
        _repository.FinishEncounterAsync(encounterId, cancellationToken);

    public Task GetAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        _repository.GetAudioAsync(encounterId, cancellationToken);

    public Task DeleteAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        _repository.DeleteAudioAsync(encounterId, cancellationToken);

    public Task GetTranscriptAsync(Guid encounterId, CancellationToken cancellationToken) =>
        _repository.GetTranscriptAsync(encounterId, cancellationToken);
}