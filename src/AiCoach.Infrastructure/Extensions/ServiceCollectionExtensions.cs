using AiCoach.Core.Interfaces;
using AiCoach.Infrastructure.Data;
using AiCoach.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace AiCoach.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database — EnableDynamicJson required for Dictionary<string,int> jsonb columns (Npgsql 8+)
        var dsBuilder = new NpgsqlDataSourceBuilder(configuration.GetConnectionString("Database"));
        dsBuilder.EnableDynamicJson();
        dsBuilder.UseVector();
        var dataSource = dsBuilder.Build();

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(dataSource, npgsql => npgsql.UseVector()));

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
