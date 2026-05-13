using PdfProcessing.Application.Abstractions;
using PdfProcessing.Application.Common;

namespace PdfProcessing.Application.Uploads;

public sealed class PdfUploadValidator : IPdfUploadValidator
{
    public string? GetValidationError(IFormFile? file)
    {
        if (file is null)
        {
            return "Файл не передан.";
        }

        if (file.Length == 0)
        {
            return "Файл пустой.";
        }

        if (file.Length > PdfUploadConstraints.MaxFileSizeBytes)
        {
            return $"Размер файла превышает {PdfUploadConstraints.MaxFileSizeBytes / 1024 / 1024} МБ.";
        }

        var contentType = file.ContentType?.ToLowerInvariant();
        var validContentType = contentType is ("application/pdf" or "application/x-pdf" or "application/octet-stream");
        if (!validContentType)
        {
            return "Ожидается Content-Type application/pdf или application/octet-stream для .pdf.";
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension != ".pdf")
        {
            return "Расширение файла должно быть .pdf.";
        }

        return null;
    }
}
