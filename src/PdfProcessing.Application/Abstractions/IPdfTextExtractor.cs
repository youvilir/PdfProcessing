namespace PdfProcessing.Application.Abstractions;

/// <summary>Извлечение текста из PDF (реализация в инфраструктуре).</summary>
public interface IPdfTextExtractor
{
    string ExtractAllText(string filePath);
}
