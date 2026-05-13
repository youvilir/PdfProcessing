namespace PdfProcessing.Contracts;

/// <summary>
/// Сообщение для постановки PDF-документа в очередь на извлечение текста.
/// </summary>
public sealed record ProcessPdfDocumentMessage(Guid DocumentId);
