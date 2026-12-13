
using System.Text.Json;
using Confluent.Kafka;
using InventoryHub.Worker.Models;

namespace InventoryHub.Worker.Consumers;

public class StockEventConsumer : BackgroundService
{
    private readonly ILogger<StockEventConsumer> _logger;
    private readonly IConfiguration _configuration;

    public StockEventConsumer(
        ILogger<StockEventConsumer> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        return Task.Run(() => ConsumeMessages(stoppingToken), stoppingToken);
    }

    private void ConsumeMessages(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers =
                _configuration["Kafka:BootstrapServers"],

            GroupId =
                _configuration["Kafka:GroupId"],

            AutoOffsetReset = AutoOffsetReset.Earliest,

            EnableAutoCommit = false
        };

        using var consumer =
            new ConsumerBuilder<string, string>(config).Build();

        var topic =
            _configuration["Kafka:StockTopic"]
            ?? "stock-events";

        consumer.Subscribe(topic);

        _logger.LogInformation(
            "Kafka consumer subscribed to {Topic}",
            topic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(stoppingToken);

                    if (result?.Message?.Value is null)
                        continue;

                    var stockEvent =
                        JsonSerializer.Deserialize<StockChangedEvent>(
                            result.Message.Value);

                    if (stockEvent is null)
                        throw new InvalidOperationException(
                            "Could not deserialize stock event.");

                    _logger.LogInformation(
                        """
                        STOCK EVENT RECEIVED
                        Product ID: {ProductId}
                        Movement Type: {MovementType}
                        Quantity: {Quantity}
                        Available Quantity: {AvailableQuantity}
                        Occurred At: {OccurredAt}
                        """,
                        stockEvent.ProductId,
                        stockEvent.MovementType,
                        stockEvent.Quantity,
                        stockEvent.AvailableQuantity,
                        stockEvent.OccurredAt);

                    // Commit only after successful processing.
                    consumer.Commit(result);
                }
                catch (ConsumeException ex)
                {
                    _logger.LogError(
                        ex,
                        "Kafka consumption error.");
                }
                catch (JsonException ex)
                {
                    _logger.LogError(
                        ex,
                        "Invalid stock event JSON.");
                }
                catch (InvalidOperationException ex)
                {
                    _logger.LogError(
                        ex,
                        "Stock event processing failed.");
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation(
                "Kafka consumer is shutting down.");
        }
        finally
        {
            consumer.Close();
        }
    }
}
