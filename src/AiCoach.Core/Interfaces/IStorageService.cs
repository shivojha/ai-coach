namespace AiCoach.Core.Interfaces;

public interface IStorageService
{
    Task<string> UploadAudioAsync(Guid sessionId, Stream stream, string fileName, CancellationToken ct = default);
    Task<Stream> DownloadAudioAsync(string audioUrl, CancellationToken ct = default);
    Task DeleteAudioAsync(string audioUrl, CancellationToken ct = default);
    Task<string> GetAudioSasUrlAsync(string audioUrl, TimeSpan expiry, CancellationToken ct = default);
}
