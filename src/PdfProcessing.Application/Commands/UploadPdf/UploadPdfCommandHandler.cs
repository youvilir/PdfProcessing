using MediatR;
using PdfProcessing.Application.Abstractions;
using PdfProcessing.Application.Models;
using PdfProcessing.Domain;
using PdfProcessing.Domain.Entities;

namespace PdfProcessing.Application.Commands.UploadPdf;

public sealed class UploadPdfCommandHandler(
    IPdfDocumentRepository documents,
    IFileStorage fileStorage,
    IPdfUploadValidator uploadValidator,
    IPdfJobPublisher jobPublisher,
    ILogger<UploadPdfCommandHandler> logger)
    : IRequestHandler<UploadPdfCommand, UploadPdfOutcome>
{
    public async Task<UploadPdfOutcome> Handle(UploadPdfCommand request, CancellationToken cancellationToken)
    {
        var validationError = uploadValidator.GetValidationError(request.File);
        if (validationError is not null)
        {
            return new UploadPdfValidationFailed(validationError);
        }

        var file = request.File!;
        var id = Guid.NewGuid();
        var originalName = Path.GetFileName(file.FileName);

        string physicalPath;
        await using (var readStream = file.OpenReadStream())
        {
            physicalPath = await fileStorage.SavePdfAsync(id, readStream, cancellationToken);
        }

        var now = DateTime.UtcNow;
        var entity = new PdfDocument
        {
            Id = id,
            OriginalFileName = originalName,
            StoragePath = physicalPath,
            Status = DocumentProcessingStatus.Pending,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        documents.Add(entity);
        await documents.SaveChangesAsync(cancellationToken);

        try
        {
            await jobPublisher.PublishProcessJobAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Не удалось опубликовать задачу для {DocumentId}", id);
            entity.Status = DocumentProcessingStatus.Failed;
            entity.ProcessingError = "Ошибка публикации в очередь.";
            entity.UpdatedAtUtc = DateTime.UtcNow;
            await documents.SaveChangesAsync(cancellationToken);
            fileStorage.TryDelete(physicalPath);
            return new UploadPdfQueuePublishFailed();
        }

        var dto = new PdfDocumentCreatedDto(entity.Id, entity.OriginalFileName, entity.Status, entity.CreatedAtUtc);
        return new UploadPdfSucceeded(dto);
    }
}
