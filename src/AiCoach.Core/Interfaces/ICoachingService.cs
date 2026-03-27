using AiCoach.Core.Models.Responses;

namespace AiCoach.Core.Interfaces;

public interface ICoachingService
{
    Task<CoachingResult> AnalyzeAsync(
        string transcript,
        string? role,
        string? company,
        IEnumerable<string> pastSessionChunks,
        IEnumerable<string> knowledgeBaseChunks,
        CancellationToken ct = default);
}
