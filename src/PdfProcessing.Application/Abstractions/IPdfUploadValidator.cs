namespace PdfProcessing.Application.Abstractions;

public interface IPdfUploadValidator
{
    string? GetValidationError(IFormFile? file);
}
