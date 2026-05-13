using MediatR;
using PdfProcessing.Application.Abstractions;
using PdfProcessing.Application.Models;

namespace PdfProcessing.Application.Queries.GetPdfDocumentContent;

public sealed class GetPdfDocumentContentQueryHandler(IPdfDocumentRepository documents)
    : IRequestHandler<GetPdfDocumentContentQuery, PdfDocumentContentDto?>
{
    public Task<PdfDocumentContentDto?> Handle(
        GetPdfDocumentContentQuery request,
        CancellationToken cancellationToken) =>
        documents.GetContentSegmentAsync(request.Id, request.TextSkip, request.TextTake, cancellationToken);
}
