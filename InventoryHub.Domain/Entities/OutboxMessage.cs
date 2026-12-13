namespace InventoryHub.Domain.Entities;

public class OutboxMessage
{
    private OutboxMessage() { }

    public Guid Id { get; private set; }

    public string Type { get; private set; } = string.Empty;

    public string Payload { get; private set; } = string.Empty;

    public DateTime OccurredAt { get; private set; }

    public DateTime? ProcessedAt { get; private set; }

    public string? Error { get; private set; }

    public int RetryCount { get; private set; }

    public static OutboxMessage Create(
        string type,
        string payload)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw new ArgumentException("Message type is required.");

        if (string.IsNullOrWhiteSpace(payload))
            throw new ArgumentException("Message payload is required.");

        return new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = type,
            Payload = payload,
            OccurredAt = DateTime.UtcNow
        };
    }

    public void MarkAsProcessed()
    {
        ProcessedAt = DateTime.UtcNow;
        Error = null;
    }

    public void MarkAsFailed(string error)
    {
        RetryCount++;
        Error = error;
    }
}
