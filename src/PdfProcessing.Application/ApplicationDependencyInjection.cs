using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PdfProcessing.Application.Abstractions;
using PdfProcessing.Application.Uploads;

namespace PdfProcessing.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ApplicationDependencyInjection).Assembly));
        services.AddScoped<IPdfUploadValidator, PdfUploadValidator>();
        return services;
    }
}
