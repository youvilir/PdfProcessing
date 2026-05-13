using MediatR;
using PdfProcessing.Application.Models;

namespace PdfProcessing.Application.Queries.GetPdfDocumentContent;

public sealed record GetPdfDocumentContentQuery(Guid Id, int TextSkip, int TextTake) : IRequest<PdfDocumentContentDto?>;
