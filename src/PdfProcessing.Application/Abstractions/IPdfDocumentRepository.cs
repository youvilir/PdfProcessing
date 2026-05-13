using PdfProcessing.Application.Models;
using PdfProcessing.Domain.Entities;

namespace PdfProcessing.Application.Abstractions;

/// <summary>Порт доступа к документам (реализация — EF в инфраструктуре).</summary>
public interface IPdfDocumentRepository
{
    void Add(PdfDocument document);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    Task<(IReadOnlyList<PdfDocumentSummaryDto> Items, long TotalCount)> GetPagedSummariesAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<PdfDocumentContentDto?> GetContentSegmentAsync(
        Guid id,
        int textSkip,
        int textTake,
        CancellationToken cancellationToken);

    Task<PdfDocument?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken);
}
