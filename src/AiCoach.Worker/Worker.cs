using AiCoach.Core.Enums;
using AiCoach.Core.Interfaces;
using AiCoach.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AiCoach.Worker;

public class IngestionWorker(
    IIngestionQueue queue,
    IServiceScopeFactory scopeFactory,
    ILogger<IngestionWorker> logger) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Ingestion worker started");

        while (!stoppingToken.IsCancellationRequested)
        {
            var message = await queue.DequeueAsync(stoppingToken);

            if (message is null)
            {
                await Task.Delay(PollInterval, stoppingToken);
                continue;
            }

            var (sessionId, messageId, popReceipt) = message.Value;

            try
            {
                await ProcessIngestionAsync(sessionId, stoppingToken);
                await queue.CompleteAsync(messageId, popReceipt, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ingestion failed for session {SessionId}", sessionId);
                await queue.AbandonAsync(messageId, popReceipt, stoppingToken);
                await MarkSessionFailedAsync(sessionId, ex.Message, stoppingToken);
            }
        }
    }

    private async Task ProcessIngestionAsync(Guid sessionId, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var storage = scope.ServiceProvider.GetRequiredService<IStorageService>();
        var transcription = scope.ServiceProvider.GetRequiredService<ITranscriptionService>();
        var embedding = scope.ServiceProvider.GetRequiredService<IEmbeddingService>();

        var session = await db.Sessions.FindAsync([sessionId], ct)
            ?? throw new InvalidOperationException($"Session {sessionId} not found");

        // Step 1: Transcribe
        logger.LogInformation("Transcribing session {SessionId}", sessionId);
        session.Status = SessionStatus.Transcribing;
        await db.SaveChangesAsync(ct);

        await using var audioStream = await storage.DownloadAudioAsync(session.AudioUrl!, ct);
        var transcript = await transcription.TranscribeAsync(audioStream, session.AudioUrl!, ct);
        session.Transcript = transcript;
        await db.SaveChangesAsync(ct);

        // Step 2: Chunk and embed
        logger.LogInformation("Embedding session {SessionId}", sessionId);
        session.Status = SessionStatus.Embedding;
        await db.SaveChangesAsync(ct);

        var chunks = ChunkTranscript(transcript);
        foreach (var (content, index) in chunks.Select((c, i) => (c, i)))
        {
            var vector = await embedding.EmbedAsync(content, ct);
            db.Chunks.Add(new Core.Entities.Chunk
            {
                Id = Guid.NewGuid(),
                SessionId = sessionId,
                UserId = session.UserId,
                ChunkIndex = index,
                Content = content,
                Embedding = vector,
                CreatedAt = DateTimeOffset.UtcNow
            });
        }

        session.Status = SessionStatus.Ready;
        await db.SaveChangesAsync(ct);
        logger.LogInformation("Session {SessionId} ingestion complete. {ChunkCount} chunks", sessionId, chunks.Count);
    }

    private static List<string> ChunkTranscript(string transcript)
    {
        // Chunk by paragraph with 1-sentence overlap
        var paragraphs = transcript
            .Split(["\n\n", "\r\n\r\n"], StringSplitOptions.RemoveEmptyEntries)
            .Where(p => p.Trim().Length > 50)
            .ToList();

        if (paragraphs.Count == 0)
            return [transcript];

        return paragraphs;
    }

    private async Task MarkSessionFailedAsync(Guid sessionId, string error, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var session = await db.Sessions.FindAsync([sessionId], ct);
        if (session is null) return;
        session.Status = SessionStatus.Failed;
        session.ErrorMessage = error;
        await db.SaveChangesAsync(ct);
    }
}
