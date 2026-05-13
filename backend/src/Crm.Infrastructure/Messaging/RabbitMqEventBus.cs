using System.Text;
using System.Text.Json;
using Crm.Application.Abstractions;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace Crm.Infrastructure.Messaging;

public sealed class RabbitMqEventBus(IConfiguration configuration) : IEventBus, IAsyncDisposable
{
    private readonly ConnectionFactory _factory = new()
    {
        Uri = new Uri(configuration.GetConnectionString("RabbitMq") ?? "amqp://guest:guest@localhost:5672")
    };

    private IConnection? _connection;
    private IChannel? _channel;

    public async Task PublishAsync<TMessage>(string queue, TMessage message, CancellationToken cancellationToken)
    {
        _connection ??= await _factory.CreateConnectionAsync(cancellationToken);
        _channel ??= await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await _channel.QueueDeclareAsync(queue, durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
        await _channel.BasicPublishAsync(exchange: string.Empty, routingKey: queue, body: body, cancellationToken: cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
        {
            await _channel.DisposeAsync();
        }

        if (_connection is not null)
        {
            await _connection.DisposeAsync();
        }
    }
}

