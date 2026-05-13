namespace PdfProcessing.Application.Abstractions;

/// <summary>Порт хранения PDF-файлов (инфраструктура реализует).</summary>
public interface IFileStorage
{
    Task<string> SavePdfAsync(Guid documentId, Stream content, CancellationToken cancellationToken);

    void TryDelete(string absolutePath);
}
