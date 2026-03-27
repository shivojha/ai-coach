using AiCoach.Core.Interfaces;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OpenAI.Audio;

namespace AiCoach.Infrastructure.Services;

public class AzureOpenAiTranscriptionService(
    IConfiguration configuration,
    ILogger<AzureOpenAiTranscriptionService> logger) : ITranscriptionService
{
    private readonly string _endpoint = configuration["Azure:OpenAi:Endpoint"]
        ?? throw new InvalidOperationException("Azure:OpenAi:Endpoint is required");
    private readonly string _apiKey = configuration["Azure:OpenAi:ApiKey"]
        ?? throw new InvalidOperationException("Azure:OpenAi:ApiKey is required");
    private readonly string _deployment = configuration["Azure:OpenAi:WhisperDeployment"] ?? "whisper";

    public async Task<string> TranscribeAsync(Stream audioStream, string fileName, CancellationToken ct = default)
    {
        logger.LogInformation("Transcribing {FileName} via Azure OpenAI Whisper", fileName);

        var client = new AzureOpenAIClient(new Uri(_endpoint), new AzureKeyCredential(_apiKey));
        var audioClient = client.GetAudioClient(_deployment);

        var extension = Path.GetExtension(fileName).TrimStart('.').ToLowerInvariant();
        var mimeType = extension switch
        {
            "mp3"  => "audio/mpeg",
            "mp4"  => "audio/mp4",
            "m4a"  => "audio/mp4",
            "wav"  => "audio/wav",
            "webm" => "audio/webm",
            _      => "audio/mpeg"
        };

        var transcription = await audioClient.TranscribeAudioAsync(
            audioStream,
            fileName,
            new AudioTranscriptionOptions { ResponseFormat = AudioTranscriptionFormat.Text },
            ct);

        var text = transcription.Value.Text;
        logger.LogInformation("Transcription complete. Length={Length} chars", text.Length);

        return text;
    }
}
