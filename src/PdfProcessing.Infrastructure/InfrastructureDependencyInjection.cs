using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PdfProcessing.Application.Abstractions;
using PdfProcessing.Infrastructure.Configuration;
using PdfProcessing.Infrastructure.Extraction;
using PdfProcessing.Infrastructure.Messaging;
using PdfProcessing.Infrastructure.Persistence;
using PdfProcessing.Infrastructure.Persistence.Repositories;
using PdfProcessing.Infrastructure.Storage;

namespace PdfProcessing.Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddWebInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Задайте ConnectionStrings:DefaultConnection.");

        AddPersistenceCore(services, connectionString);
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));
        services.Configure<StorageOptions>(configuration.GetSection(StorageOptions.SectionName));
        services.AddScoped<IFileStorage, LocalPdfFileStorage>();
        services.AddSingleton<IPdfJobPublisher, RabbitMqPdfJobPublisher>();
        return services;
    }

    public static IServiceCollection AddWorkerInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Задайте ConnectionStrings:DefaultConnection.");

        AddPersistenceCore(services, connectionString);
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));
        return services;
    }

    private static void AddPersistenceCore(IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(2), null);
            }));

        services.AddScoped<IPdfDocumentRepository, PdfDocumentRepository>();
        services.AddSingleton<IPdfTextExtractor, PdfPigTextExtractor>();
    }
}
