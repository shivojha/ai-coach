using AiCoach.Core.Interfaces;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OpenAI.Embeddings;

namespace AiCoach.Infrastructure.Services;

public class AzureOpenAiEmbeddingService(
    IConfiguration configuration,
    ILogger<AzureOpenAiEmbeddingService> logger) : IEmbeddingService
{
    private readonly string _endpoint = configuration["Azure:OpenAi:Endpoint"]
        ?? throw new InvalidOperationException("Azure:OpenAi:Endpoint is required");
    private readonly string _apiKey = configuration["Azure:OpenAi:ApiKey"]
        ?? throw new InvalidOperationException("Azure:OpenAi:ApiKey is required");
    private readonly string _deployment = configuration["Azure:OpenAi:EmbeddingDeployment"] ?? "text-embedding-3-small";

    public async Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
    {
        var client = BuildClient();
        var result = await client.GenerateEmbeddingAsync(text, cancellationToken: ct);
        return result.Value.ToFloats().ToArray();
    }

    public async Task<float[][]> EmbedBatchAsync(IEnumerable<string> texts, CancellationToken ct = default)
    {
        var textList = texts.ToList();
        logger.LogInformation("Embedding batch of {Count} chunks", textList.Count);

        var client = BuildClient();
        var result = await client.GenerateEmbeddingsAsync(textList, cancellationToken: ct);

        return result.Value.Select(e => e.ToFloats().ToArray()).ToArray();
    }

    private EmbeddingClient BuildClient()
    {
        var aoaiClient = new AzureOpenAIClient(new Uri(_endpoint), new AzureKeyCredential(_apiKey));
        return aoaiClient.GetEmbeddingClient(_deployment);
    }
}
