using AiCoach.Core.Entities;
using AiCoach.Core.Enums;
using AiCoach.Core.Interfaces;
using AiCoach.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Pgvector.EntityFrameworkCore;

namespace AiCoach.Worker;

public class CoachingWorker(
    ICoachingQueue queue,
    IServiceScopeFactory scopeFactory,
    ILogger<CoachingWorker> logger) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);
    private const int TopKChunks = 5;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Coaching worker started");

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
                await ProcessCoachingAsync(sessionId, stoppingToken);
                await queue.CompleteAsync(messageId, popReceipt, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Coaching failed for session {SessionId}", sessionId);
                await queue.AbandonAsync(messageId, popReceipt, stoppingToken);
                await MarkCoachingFailedAsync(sessionId, ex.Message, stoppingToken);
            }
        }
    }

    private async Task ProcessCoachingAsync(Guid sessionId, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var embedding = scope.ServiceProvider.GetRequiredService<IEmbeddingService>();
        var coaching = scope.ServiceProvider.GetRequiredService<ICoachingService>();

        var session = await db.Sessions
            .FirstOrDefaultAsync(s => s.Id == sessionId, ct)
            ?? throw new InvalidOperationException($"Session {sessionId} not found");

        session.CoachingStatus = CoachingStatus.Processing;
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Running coaching analysis for session {SessionId}", sessionId);

        // Embed transcript for RAG retrieval
        var queryVector = await embedding.EmbedAsync(session.Transcript!, ct);
        var vectorLiteral = $"[{string.Join(",", queryVector)}]";

        // Personal memory RAG: top-K chunks from user's past sessions (raw SQL for pgvector <=> operator)
        var pastChunks = await db.Chunks
            .FromSqlRaw(
                """
                SELECT * FROM "Chunks"
                WHERE "UserId" = {0} AND "SessionId" != {1}
                ORDER BY "Embedding" <=> {2}::vector
                LIMIT {3}
                """,
                session.UserId, sessionId, vectorLiteral, TopKChunks)
            .Select(c => c.Content)
            .ToListAsync(ct);

        // Knowledge base RAG: top-K coaching knowledge chunks
        var kbChunks = await db.KnowledgeChunks
            .FromSqlRaw(
                """
                SELECT * FROM "KnowledgeChunks"
                ORDER BY "Embedding" <=> {0}::vector
                LIMIT {1}
                """,
                vectorLiteral, TopKChunks)
            .Select(k => k.Content)
            .ToListAsync(ct);

        var result = await coaching.AnalyzeAsync(
            session.Transcript!,
            session.Role,
            session.Company,
            pastChunks,
            kbChunks,
            ct);

        var existing = await db.Feedbacks.FirstOrDefaultAsync(f => f.SessionId == sessionId, ct);
        if (existing is null)
        {
            db.Feedbacks.Add(new Feedback
            {
                Id = Guid.NewGuid(),
                SessionId = sessionId,
                CommunicationScore = result.CommunicationScore,
                ConfidenceScore = result.ConfidenceScore,
                ContentScore = result.ContentScore,
                FillerWords = result.FillerWords,
                StarAssessment = result.StarAssessment,
                Suggestions = result.Suggestions,
                ComparisonToPrevious = result.ComparisonToPrevious,
                CreatedAt = DateTimeOffset.UtcNow
            });
        }

        session.CoachingStatus = CoachingStatus.Ready;
        await db.SaveChangesAsync(ct);
        logger.LogInformation("Coaching complete for session {SessionId}", sessionId);
    }

    private async Task MarkCoachingFailedAsync(Guid sessionId, string error, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var session = await db.Sessions.FindAsync([sessionId], ct);
        if (session is null) return;
        session.CoachingStatus = CoachingStatus.Failed;
        session.ErrorMessage = error;
        await db.SaveChangesAsync(ct);
    }
}
