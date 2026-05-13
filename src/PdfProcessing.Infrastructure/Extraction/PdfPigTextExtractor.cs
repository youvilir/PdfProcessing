using System.Text;
using PdfProcessing.Application.Abstractions;
using UglyToad.PdfPig;

namespace PdfProcessing.Infrastructure.Extraction;

public sealed class PdfPigTextExtractor : IPdfTextExtractor
{
    public string ExtractAllText(string filePath)
    {
        var builder = new StringBuilder();
        using var document = PdfDocument.Open(filePath);
        foreach (var page in document.GetPages())
        {
            builder.AppendLine(page.Text);
        }

        return builder.ToString();
    }
}
