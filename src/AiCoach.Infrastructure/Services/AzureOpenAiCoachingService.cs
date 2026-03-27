using System.Text;
using System.Text.Json;
using AiCoach.Core.Interfaces;
using AiCoach.Core.Models.Responses;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

namespace AiCoach.Infrastructure.Services;

public class AzureOpenAiCoachingService(
    IConfiguration configuration,
    ILogger<AzureOpenAiCoachingService> logger) : ICoachingService
{
    private readonly string _endpoint = configuration["Azure:OpenAi:Endpoint"]
        ?? throw new InvalidOperationException("Azure:OpenAi:Endpoint is required");
    private readonly string _apiKey = configuration["Azure:OpenAi:ApiKey"]
        ?? throw new InvalidOperationException("Azure:OpenAi:ApiKey is required");
    private readonly string _deployment = configuration["Azure:OpenAi:ChatDeployment"] ?? "gpt-5.4-mini";

    private const string SystemPrompt = """
        You are an expert interview coach with 20 years of experience coaching software engineers
        at top technology companies. You give direct, honest, and actionable feedback.

        Analyse the interview transcript provided and return feedback in the following JSON format only:
        {
          "communicationScore": <int 1-10>,
          "confidenceScore": <int 1-10>,
          "contentScore": <int 1-10>,
          "fillerWords": { "<word>": <count> },
          "starAssessment": "<assessment of STAR method usage>",
          "suggestions": ["<suggestion 1>", "<suggestion 2>", "<suggestion 3>"],
          "comparisonToPrevious": "<comparison to past sessions or null if first session>"
        }

        Scoring guide:
        - communicationScore: clarity, structure, pacing, filler word usage
        - confidenceScore: assertiveness, hedging language, directness
        - contentScore: relevance, specificity, STAR adherence, examples used

        Be specific and reference exact moments from the transcript. Do not be generic.
        Return only valid JSON — no markdown, no explanation outside the JSON.
        """;

    public async Task<CoachingResult> AnalyzeAsync(
        string transcript,
        string? role,
        string? company,
        IEnumerable<string> pastSessionChunks,
        IEnumerable<string> knowledgeBaseChunks,
        CancellationToken ct = default)
    {
        var client = new AzureOpenAIClient(new Uri(_endpoint), new AzureKeyCredential(_apiKey));
        var chatClient = client.GetChatClient(_deployment);

        var userPrompt = BuildUserPrompt(transcript, role, company, pastSessionChunks, knowledgeBaseChunks);

        logger.LogInformation("Calling {Deployment} for coaching analysis. Prompt length={Length}",
            _deployment, userPrompt.Length);

        var response = await chatClient.CompleteChatAsync(
            [
                new SystemChatMessage(SystemPrompt),
                new UserChatMessage(userPrompt)
            ],
            new ChatCompletionOptions
            {
                ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat(),
                Temperature = 0.3f,    // lower = more consistent scoring
                MaxOutputTokenCount = 1500
            },
            ct);

        var json = response.Value.Content[0].Text;
        logger.LogInformation("Coaching response received. Length={Length}", json.Length);

        return ParseResult(json);
    }

    private static string BuildUserPrompt(
        string transcript,
        string? role,
        string? company,
        IEnumerable<string> pastChunks,
        IEnumerable<string> kbChunks)
    {
        var sb = new StringBuilder();

        if (role is not null || company is not null)
        {
            sb.AppendLine("## Interview Context");
            if (role is not null) sb.AppendLine($"Role: {role}");
            if (company is not null) sb.AppendLine($"Company: {company}");
            sb.AppendLine();
        }

        var pastList = pastChunks.ToList();
        if (pastList.Count > 0)
        {
            sb.AppendLine("## Candidate's Past Session History (for comparison)");
            foreach (var chunk in pastList)
                sb.AppendLine($"- {chunk}");
            sb.AppendLine();
        }

        var kbList = kbChunks.ToList();
        if (kbList.Count > 0)
        {
            sb.AppendLine("## Relevant Coaching Knowledge");
            foreach (var chunk in kbList)
                sb.AppendLine($"- {chunk}");
            sb.AppendLine();
        }

        sb.AppendLine("## Interview Transcript to Analyse");
        sb.AppendLine(transcript);

        return sb.ToString();
    }

    private CoachingResult ParseResult(string json)
    {
        try
        {
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var fillerWords = new Dictionary<string, int>();
            if (root.TryGetProperty("fillerWords", out var fw))
                foreach (var prop in fw.EnumerateObject())
                    fillerWords[prop.Name] = prop.Value.GetInt32();

            var suggestions = new List<string>();
            if (root.TryGetProperty("suggestions", out var sg))
                foreach (var item in sg.EnumerateArray())
                    suggestions.Add(item.GetString() ?? string.Empty);

            return new CoachingResult(
                CommunicationScore: root.GetProperty("communicationScore").GetInt32(),
                ConfidenceScore: root.GetProperty("confidenceScore").GetInt32(),
                ContentScore: root.GetProperty("contentScore").GetInt32(),
                FillerWords: fillerWords,
                StarAssessment: root.GetProperty("starAssessment").GetString() ?? string.Empty,
                Suggestions: suggestions,
                ComparisonToPrevious: root.TryGetProperty("comparisonToPrevious", out var ctp)
                    ? ctp.GetString()
                    : null
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to parse coaching response JSON: {Json}", json);
            throw new InvalidOperationException("Coaching response could not be parsed", ex);
        }
    }
}
