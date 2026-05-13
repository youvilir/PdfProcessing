using MediatR;

namespace PdfProcessing.Application.Commands.ProcessPdfDocument;

public sealed record ProcessPdfDocumentCommand(Guid DocumentId) : IRequest<Unit>;
