namespace PdfProcessing.Domain.Entities;

public sealed class PdfDocument
{
    public Guid Id { get; set; }
    public required string OriginalFileName { get; set; }
    public required string StoragePath { get; set; }
    public DocumentProcessingStatus Status { get; set; }
    public string? ExtractedText { get; set; }
    public string? ProcessingError { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
