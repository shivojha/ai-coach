namespace AiCoach.Core.Interfaces;

public interface IIngestionQueue
{
    Task EnqueueAsync(Guid sessionId, CancellationToken ct = default);
    Task<(Guid SessionId, string MessageId, string PopReceipt)?> DequeueAsync(CancellationToken ct = default);
    Task CompleteAsync(string messageId, string popReceipt, CancellationToken ct = default);
    Task AbandonAsync(string messageId, string popReceipt, CancellationToken ct = default);
}

public interface ICoachingQueue
{
    Task EnqueueAsync(Guid sessionId, CancellationToken ct = default);
    Task<(Guid SessionId, string MessageId, string PopReceipt)?> DequeueAsync(CancellationToken ct = default);
    Task CompleteAsync(string messageId, string popReceipt, CancellationToken ct = default);
    Task AbandonAsync(string messageId, string popReceipt, CancellationToken ct = default);
}
