namespace AudioTranscription.Messages;

/// <summary>Message published to RabbitMQ when a transcription job is created.</summary>
public sealed record TranscriptionJobMessage(Guid JobId, Guid AudioRecordingId, string QueueName);