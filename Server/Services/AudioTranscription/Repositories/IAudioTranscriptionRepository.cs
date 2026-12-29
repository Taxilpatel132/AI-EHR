using AudioTranscription.Models;

namespace AudioTranscription.Repositories;

public interface IAudioTranscriptionRepository
{
    Task SaveAudioAsync(AudioFile audioFile, CancellationToken cancellationToken);
    Task<AudioFile?> GetAudioFileByEncounterIdAsync(Guid encounterId, CancellationToken cancellationToken);
    Task<Guid> SaveTranscriptionJobAsync(Guid audioRecordingId, CancellationToken cancellationToken);
}
