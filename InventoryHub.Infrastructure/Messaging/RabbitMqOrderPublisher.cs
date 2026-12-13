
using System.Text;
using System.Text.Json;
using InventoryHub.Application.Abstractions;
using InventoryHub.Application.Events;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace InventoryHub.Infrastructure.Messaging;

public sealed class RabbitMqOrderPublisher : IOrderEventPublisher, IAsyncDisposable
{
    private const string QueueName = "order-created";

    private readonly IConfiguration _configuration;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private IConnection? _connection;
    private IChannel? _channel;

    public RabbitMqOrderPublisher(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task PublishAsync(
        OrderCreatedEvent orderEvent,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderEvent);

        await _lock.WaitAsync(cancellationToken);

        try
        {
            await EnsureConnectionAsync(cancellationToken);

            var body = Encoding.UTF8.GetBytes(
                JsonSerializer.Serialize(orderEvent));

            var properties = new BasicProperties
            {
                Persistent = true,
                ContentType = "application/json"
            };

            await _channel!.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: QueueName,
                mandatory: true,
                basicProperties: properties,
                body: body,
                cancellationToken: cancellationToken);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task EnsureConnectionAsync(
        CancellationToken cancellationToken)
    {
        if (_connection is not null &&
            _connection.IsOpen &&
            _channel is not null &&
            _channel.IsOpen)
        {
            return;
        }

        if (_channel is not null)
        {
            await _channel.DisposeAsync();
            _channel = null;
        }

        if (_connection is not null)
        {
            await _connection.DisposeAsync();
            _connection = null;
        }

        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = int.TryParse(
                _configuration["RabbitMQ:Port"],
                out var port) ? port : 5672,
            UserName = _configuration["RabbitMQ:UserName"] ?? "guest",
            Password = _configuration["RabbitMQ:Password"] ?? "guest"
        };

        _connection = await factory.CreateConnectionAsync(cancellationToken);

        _channel = await _connection.CreateChannelAsync(
            cancellationToken: cancellationToken);

        await _channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await _lock.WaitAsync();

        try
        {
            if (_channel is not null)
            {
                await _channel.DisposeAsync();
                _channel = null;
            }

            if (_connection is not null)
            {
                await _connection.DisposeAsync();
                _connection = null;
            }
        }
        finally
        {
            _lock.Release();
            _lock.Dispose();
        }
    }
}
