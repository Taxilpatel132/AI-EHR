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

    public async Task<AudioFile?> GetAudioFileByEncounterIdAsync(Guid encounterId, CancellationToken cancellationToken) =>
        await dbContext.AudioFiles.FirstOrDefaultAsync(a => a.EncounterId == encounterId, cancellationToken);

    public async Task<Guid> SaveTranscriptionJobAsync(Guid audioRecordingId, CancellationToken cancellationToken)
    {
        var job = new TranscriptionJob
        {
            AudioRecordingId = audioRecordingId,
            Status = "Pending",
            Progress = 0,
            CreatedAt = DateTime.UtcNow
        };
        dbContext.TranscriptionJobs.Add(job);
        await dbContext.SaveChangesAsync(cancellationToken);
        return job.Id;
    }
}
