namespace AiCoach.Core.Interfaces;

public interface ITranscriptionService
{
    Task<string> TranscribeAsync(Stream audioStream, string fileName, CancellationToken ct = default);
}
