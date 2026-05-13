using MediatR;
using PdfProcessing.Application.Models;

namespace PdfProcessing.Application.Commands.UploadPdf;

public sealed record UploadPdfCommand(IFormFile? File) : IRequest<UploadPdfOutcome>;

public abstract record UploadPdfOutcome;

public sealed record UploadPdfSucceeded(PdfDocumentCreatedDto Dto) : UploadPdfOutcome;

public sealed record UploadPdfValidationFailed(string Message) : UploadPdfOutcome;

public sealed record UploadPdfQueuePublishFailed : UploadPdfOutcome;
