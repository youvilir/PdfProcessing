using PdfProcessing.Domain;

namespace PdfProcessing.Application.Models;

public sealed record PdfDocumentCreatedDto(Guid Id, string FileName, DocumentProcessingStatus Status, DateTime CreatedAtUtc);

public sealed record PdfDocumentSummaryDto(Guid Id, string FileName, DocumentProcessingStatus Status, DateTime CreatedAtUtc);

public sealed record PagedPdfDocumentsDto(
    IReadOnlyList<PdfDocumentSummaryDto> Items,
    int Page,
    int PageSize,
    long TotalCount,
    int TotalPages);

public sealed record PdfDocumentContentDto(
    Guid Id,
    DocumentProcessingStatus Status,
    string? ExtractedText,
    int? ExtractedTextTotalLength,
    int ExtractedTextSkip,
    int ExtractedTextTake,
    bool HasMoreExtractedText,
    string? ProcessingError);
