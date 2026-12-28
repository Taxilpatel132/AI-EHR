using AudioTranscription.Models;
using Microsoft.EntityFrameworkCore;

namespace AudioTranscription.Repositories;

public sealed class AudioTranscriptionRepository(
    AudioTranscriptionDbContext dbContext) : IAudioTranscriptionRepository
{
    public async Task SaveAudioAsync(AudioFile audioFile, CancellationToken cancellationToken)
    {
        dbContext.AudioFiles.Add(audioFile);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
