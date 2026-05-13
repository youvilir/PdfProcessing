using MediatR;
using PdfProcessing.Application.Abstractions;
using PdfProcessing.Domain;

namespace PdfProcessing.Application.Commands.ProcessPdfDocument;

public sealed class ProcessPdfDocumentCommandHandler(
    IPdfDocumentRepository documents,
    IPdfTextExtractor extractor,
    ILogger<ProcessPdfDocumentCommandHandler> logger)
    : IRequestHandler<ProcessPdfDocumentCommand, Unit>
{
    public async Task<Unit> Handle(ProcessPdfDocumentCommand request, CancellationToken cancellationToken)
    {
        var doc = await documents.GetByIdForUpdateAsync(request.DocumentId, cancellationToken);
        if (doc is null)
        {
            logger.LogWarning("Документ {DocumentId} не найден в БД, пропуск.", request.DocumentId);
            return Unit.Value;
        }

        if (doc.Status == DocumentProcessingStatus.Completed)
        {
            logger.LogInformation("Документ {DocumentId} уже обработан.", request.DocumentId);
            return Unit.Value;
        }

        var now = DateTime.UtcNow;
        doc.Status = DocumentProcessingStatus.Processing;
        doc.UpdatedAtUtc = now;
        doc.ProcessingError = null;
        await documents.SaveChangesAsync(cancellationToken);

        if (!File.Exists(doc.StoragePath))
        {
            doc.Status = DocumentProcessingStatus.Failed;
            doc.ProcessingError = "Файл на диске не найден.";
            doc.UpdatedAtUtc = DateTime.UtcNow;
            await documents.SaveChangesAsync(cancellationToken);
            logger.LogError("Файл {Path} для документа {DocumentId} отсутствует.", doc.StoragePath, request.DocumentId);
            return Unit.Value;
        }

        try
        {
            var text = extractor.ExtractAllText(doc.StoragePath);
            doc.Status = DocumentProcessingStatus.Completed;
            doc.ExtractedText = text;
            doc.ProcessingError = null;
            doc.UpdatedAtUtc = DateTime.UtcNow;
            await documents.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Документ {DocumentId} успешно обработан.", request.DocumentId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Сбой извлечения текста для {DocumentId}", request.DocumentId);
            doc.Status = DocumentProcessingStatus.Failed;
            doc.ProcessingError = ex.Message.Length > 4000 ? ex.Message[..4000] : ex.Message;
            doc.UpdatedAtUtc = DateTime.UtcNow;
            await documents.SaveChangesAsync(cancellationToken);
        }

        return Unit.Value;
    }
}
