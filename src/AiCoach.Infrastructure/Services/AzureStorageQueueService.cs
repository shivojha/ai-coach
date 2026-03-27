using System.Text.Json;
using AiCoach.Core.Interfaces;
using Azure.Storage.Queues;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AiCoach.Infrastructure.Services;

public class AzureStorageIngestionQueue(IConfiguration configuration, ILogger<AzureStorageIngestionQueue> logger)
    : AzureStorageQueueBase(configuration["Azure:Storage:ConnectionString"]!, "aicoach-ingestion-queue", logger), IIngestionQueue;

public class AzureStorageCoachingQueue(IConfiguration configuration, ILogger<AzureStorageCoachingQueue> logger)
    : AzureStorageQueueBase(configuration["Azure:Storage:ConnectionString"]!, "aicoach-coaching-queue", logger), ICoachingQueue;

public abstract class AzureStorageQueueBase
{
    private readonly QueueClient _queue;
    private readonly ILogger _logger;

    protected AzureStorageQueueBase(string connectionString, string queueName, ILogger logger)
    {
        _logger = logger;
        _queue = new QueueClient(connectionString, queueName, new QueueClientOptions
        {
            MessageEncoding = QueueMessageEncoding.Base64
        });
        _queue.CreateIfNotExists();
    }

    public async Task EnqueueAsync(Guid sessionId, CancellationToken ct = default)
    {
        var message = JsonSerializer.Serialize(new { SessionId = sessionId });
        await _queue.SendMessageAsync(message, cancellationToken: ct);
        _logger.LogInformation("Enqueued session {SessionId}", sessionId);
    }

    public async Task<(Guid SessionId, string MessageId, string PopReceipt)?> DequeueAsync(CancellationToken ct = default)
    {
        var response = await _queue.ReceiveMessageAsync(visibilityTimeout: TimeSpan.FromMinutes(5), ct);
        if (response?.Value is null) return null;

        var msg = response.Value;
        var payload = JsonSerializer.Deserialize<JsonElement>(msg.MessageText);
        var sessionId = payload.GetProperty("SessionId").GetGuid();

        return (sessionId, msg.MessageId, msg.PopReceipt);
    }

    public async Task CompleteAsync(string messageId, string popReceipt, CancellationToken ct = default)
    {
        await _queue.DeleteMessageAsync(messageId, popReceipt, ct);
        _logger.LogInformation("Completed queue message {MessageId}", messageId);
    }

    public async Task AbandonAsync(string messageId, string popReceipt, CancellationToken ct = default)
    {
        // Make message immediately visible again for retry
        await _queue.UpdateMessageAsync(messageId, popReceipt, visibilityTimeout: TimeSpan.Zero, cancellationToken: ct);
        _logger.LogWarning("Abandoned queue message {MessageId}", messageId);
    }
}
