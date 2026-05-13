using MediatR;
using PdfProcessing.Application.Abstractions;
using PdfProcessing.Application.Common;
using PdfProcessing.Application.Models;

namespace PdfProcessing.Application.Queries.ListPdfDocuments;

public sealed class ListPdfDocumentsQueryHandler(IPdfDocumentRepository documents)
    : IRequestHandler<ListPdfDocumentsQuery, PagedPdfDocumentsDto>
{
    public async Task<PagedPdfDocumentsDto> Handle(
        ListPdfDocumentsQuery request,
        CancellationToken cancellationToken)
    {
        var page = Math.Max(PagingConstraints.DefaultPage, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, PagingConstraints.MaxPageSize);

        var (items, total) = await documents.GetPagedSummariesAsync(page, pageSize, cancellationToken);
        var totalPages = total == 0 ? 0 : (int)Math.Ceiling(total / (double)pageSize);
        return new PagedPdfDocumentsDto(items, page, pageSize, total, totalPages);
    }
}
