using Microsoft.Extensions.Options;
using PdfProcessing.Application.Abstractions;
using PdfProcessing.Infrastructure.Configuration;

namespace PdfProcessing.Infrastructure.Storage;

public sealed class LocalPdfFileStorage(IOptions<StorageOptions> options, ILogger<LocalPdfFileStorage> logger)
    : IFileStorage
{
    private readonly StorageOptions _options = options.Value;

    public async Task<string> SavePdfAsync(Guid documentId, Stream content, CancellationToken cancellationToken)
    {
        var root = Path.GetFullPath(_options.RootPath);
        Directory.CreateDirectory(root);
        var physicalPath = Path.Combine(root, $"{documentId:N}.pdf");

        await using (var destination = File.Create(physicalPath))
        {
            await content.CopyToAsync(destination, cancellationToken);
        }

        return physicalPath;
    }

    public void TryDelete(string absolutePath)
    {
        try
        {
            if (File.Exists(absolutePath))
            {
                File.Delete(absolutePath);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Не удалось удалить файл {Path}", absolutePath);
        }
    }
}
