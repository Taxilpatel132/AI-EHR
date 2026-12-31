using AudioTranscription.Messages;

namespace AudioTranscription.Services;

public interface IRabbitMqPublisher
{
    Task PublishAsync<T>(T message, string routingKey, CancellationToken cancellationToken);
}