using AiCoach.Core.Interfaces;
using AiCoach.Infrastructure.Data;
using AiCoach.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AiCoach.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("Database"),
                npgsql => npgsql.UseVector()));

        // Azure AI services
        services.AddScoped<ITranscriptionService, AzureOpenAiTranscriptionService>();
        services.AddScoped<IEmbeddingService, AzureOpenAiEmbeddingService>();
        services.AddScoped<ICoachingService, AzureOpenAiCoachingService>();

        // Storage
        services.AddScoped<IStorageService, AzureBlobStorageService>();

        // Queues
        services.AddSingleton<IIngestionQueue, AzureStorageIngestionQueue>();
        services.AddSingleton<ICoachingQueue, AzureStorageCoachingQueue>();

        return services;
    }
}
