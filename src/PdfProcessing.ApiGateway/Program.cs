using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using PdfProcessing.Application;
using PdfProcessing.Infrastructure;
using PdfProcessing.Infrastructure.Configuration;
using PdfProcessing.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "PDF Processing API",
        Version = "v1"
    });
});

builder.Services.AddApplication();
builder.Services.AddWebInfrastructure(builder.Configuration);
builder.Services.AddHealthChecks().AddDbContextCheck<ApplicationDbContext>("database");

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

var storageRoot = Path.GetFullPath(
    app.Configuration.GetSection(StorageOptions.SectionName).Get<StorageOptions>()?.RootPath ?? "storage");
Directory.CreateDirectory(storageRoot);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
