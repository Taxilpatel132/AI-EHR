using System.Text.Json;
using AudioTranscription.Messages;
using RabbitMQ.Client;

namespace AudioTranscription.Services;

public sealed class RabbitMqPublisher(IConnection connection) : IRabbitMqPublisher, IDisposable
{
    private readonly IModel _channel = connection.CreateModel();

    public async Task PublishAsync<T>(T message, string routingKey, CancellationToken cancellationToken)
    {
        var body = JsonSerializer.SerializeToUtf8Bytes(message);
        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;

        _channel.BasicPublish(
            exchange: "",
            routingKey: routingKey,
            mandatory: false,
            basicProperties: properties,
            body: body);

        await Task.CompletedTask;
    }

    public void Dispose() => _channel?.Dispose();
}