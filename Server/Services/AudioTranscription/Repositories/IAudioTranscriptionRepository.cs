using AudioTranscription.Models;

namespace AudioTranscription.Repositories;

public interface IAudioTranscriptionRepository
{
    Task SaveAudioAsync(AudioFile audioFile, CancellationToken cancellationToken);
}
