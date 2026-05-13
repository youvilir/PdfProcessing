namespace PdfProcessing.Application.Abstractions;

public interface IPdfJobPublisher
{
    Task PublishProcessJobAsync(Guid documentId, CancellationToken cancellationToken = default);
}
