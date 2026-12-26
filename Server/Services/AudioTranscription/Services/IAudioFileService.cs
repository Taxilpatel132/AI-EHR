using AudioTranscription.DTOs;

namespace AudioTranscription.Services;

public interface IAudioFileService
{
    Task<AudioFileResponse> UploadAsync(
        UploadAudioFileRequest request,
        CancellationToken cancellationToken);

    Task<AudioFileResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
