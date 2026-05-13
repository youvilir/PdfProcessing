using MediatR;
using PdfProcessing.Application.Models;

namespace PdfProcessing.Application.Queries.ListPdfDocuments;

public sealed record ListPdfDocumentsQuery(int Page, int PageSize) : IRequest<PagedPdfDocumentsDto>;
