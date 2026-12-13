
using System.Text.Json;
using InventoryHub.Application.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace InventoryHub.Worker.Consumers;

public sealed class LowStockConsumer : BackgroundService
{
    private const string QueueName = "low-stock-queue";

    private readonly ILogger<LowStockConsumer> _logger;
    private readonly IConfiguration _configuration;

    public LowStockConsumer(
        ILogger<LowStockConsumer> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:HostName"] ?? "localhost",

            Port = int.TryParse(
                _configuration["RabbitMQ:Port"],
                out var port)
                ? port
                : 5672,

            UserName = _configuration["RabbitMQ:UserName"] ?? "guest",
            Password = _configuration["RabbitMQ:Password"] ?? "guest"
        };

        await using var connection =
            await factory.CreateConnectionAsync(stoppingToken);

        await using var channel =
            await connection.CreateChannelAsync(
                cancellationToken: stoppingToken);

        // Create the queue if it does not already exist.
        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken);

        // Process one unacknowledged message at a time.
        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false,
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, args) =>
        {
            try
            {
                var notification =
                    JsonSerializer.Deserialize<LowStockEvent>(
                        args.Body.Span);

                if (notification is null)
                {
                    throw new InvalidOperationException(
                        "Could not deserialize low-stock notification.");
                }

                _logger.LogWarning(
                    """
                    ====================================
                    LOW STOCK NOTIFICATION
                    ====================================
                    Product: {ProductName}
                    Product ID: {ProductId}
                    Available quantity: {AvailableQuantity}
                    Reorder level: {ReorderLevel}
                    Occurred at: {OccurredAt}
                    ====================================
                    """,
                    notification.ProductName,
                    notification.ProductId,
                    notification.AvailableQuantity,
                    notification.ReorderLevel,
                    notification.OccurredAt);

                // Acknowledge successful processing.
                await channel.BasicAckAsync(
                    deliveryTag: args.DeliveryTag,
                    multiple: false,
                    cancellationToken: stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to process low-stock notification.");

                // Reject the invalid message without requeueing.
                await channel.BasicNackAsync(
                    deliveryTag: args.DeliveryTag,
                    multiple: false,
                    requeue: false,
                    cancellationToken: stoppingToken);
            }
        };

        await channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        _logger.LogInformation(
            "RabbitMQ consumer started. Listening on queue: {QueueName}",
            QueueName);

        try
        {
            // Keep the background service alive until shutdown.
            await Task.Delay(
                Timeout.Infinite,
                stoppingToken);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation(
                "RabbitMQ low-stock consumer is shutting down.");
        }
    }
}
