using AiCoach.Core.Interfaces;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AiCoach.Infrastructure.Services;

public class AzureBlobStorageService(
    IConfiguration configuration,
    ILogger<AzureBlobStorageService> logger) : IStorageService
{
    private readonly string _connectionString = configuration["Azure:Storage:ConnectionString"]
        ?? throw new InvalidOperationException("Azure:Storage:ConnectionString is required");
    private readonly string _containerName = configuration["Azure:Storage:AudioContainer"] ?? "audio";

    public async Task<string> UploadAudioAsync(Guid sessionId, Stream stream, string fileName, CancellationToken ct = default)
    {
        var blobName = $"{sessionId}/{fileName}";
        var client = new BlobContainerClient(_connectionString, _containerName);
        await client.CreateIfNotExistsAsync(cancellationToken: ct);
        var blobClient = client.GetBlobClient(blobName);
        await blobClient.UploadAsync(stream, overwrite: true, ct);
        logger.LogInformation("Uploaded audio blob {BlobName}", blobName);
        return blobName;
    }

    public async Task<Stream> DownloadAudioAsync(string audioUrl, CancellationToken ct = default)
    {
        var client = new BlobContainerClient(_connectionString, _containerName);
        var blobClient = client.GetBlobClient(audioUrl);
        var response = await blobClient.DownloadStreamingAsync(cancellationToken: ct);
        return response.Value.Content;
    }

    public async Task DeleteAudioAsync(string audioUrl, CancellationToken ct = default)
    {
        var client = new BlobContainerClient(_connectionString, _containerName);
        await client.GetBlobClient(audioUrl).DeleteIfExistsAsync(cancellationToken: ct);
        logger.LogInformation("Deleted audio blob {AudioUrl}", audioUrl);
    }

    public Task<string> GetAudioSasUrlAsync(string audioUrl, TimeSpan expiry, CancellationToken ct = default)
    {
        var client = new BlobContainerClient(_connectionString, _containerName);
        var blobClient = client.GetBlobClient(audioUrl);
        var sasUri = blobClient.GenerateSasUri(BlobSasPermissions.Read, DateTimeOffset.UtcNow.Add(expiry));
        return Task.FromResult(sasUri.ToString());
    }
}
