using AudioTranscription.Models;
using AudioTranscription.Repositories;
using AudioTranscription.Messages;

namespace AudioTranscription.Services;

public sealed class ScribeService(
    IAudioTranscriptionRepository repository,
    CloudinaryService cloudinaryService,
    IRabbitMqPublisher rabbitMqPublisher) : IScribeService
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

    public async Task FinishEncounterAsync(Guid encounterId, CancellationToken cancellationToken)
    {
        var audioFile = await repository.GetAudioFileByEncounterIdAsync(encounterId, cancellationToken);
        if (audioFile == null) throw new InvalidOperationException("Audio file not found for encounter.");

        Guid jobId = await repository.SaveTranscriptionJobAsync(audioFile.Id, cancellationToken);

        var message = new TranscriptionJobMessage(jobId, audioFile.Id, "transcription.queue");
        await rabbitMqPublisher.PublishAsync(message, "transcription.queue", cancellationToken);
    }

    public Task GetAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task DeleteAudioAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task GetTranscriptAsync(Guid encounterId, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}