using Microsoft.EntityFrameworkCore;
using PdfProcessing.Application.Abstractions;
using PdfProcessing.Application.Models;
using PdfProcessing.Domain.Entities;

namespace PdfProcessing.Infrastructure.Persistence.Repositories;

public sealed class PdfDocumentRepository(ApplicationDbContext dbContext) : IPdfDocumentRepository
{
    public void Add(PdfDocument document) => dbContext.PdfDocuments.Add(document);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);

    public async Task<(IReadOnlyList<PdfDocumentSummaryDto> Items, long TotalCount)> GetPagedSummariesAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var ordered = dbContext.PdfDocuments
            .AsNoTracking()
            .OrderByDescending(d => d.CreatedAtUtc);

        var total = await ordered.LongCountAsync(cancellationToken);
        var items = await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new PdfDocumentSummaryDto(d.Id, d.OriginalFileName, d.Status, d.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<PdfDocumentContentDto?> GetContentSegmentAsync(
        Guid id,
        int textSkip,
        int textTake,
        CancellationToken cancellationToken)
    {
        var row = await dbContext.PdfDocuments
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new
            {
                d.Id,
                d.Status,
                d.ProcessingError,
                TotalLength = d.ExtractedText == null ? (int?)null : d.ExtractedText!.Length,
                Segment = d.ExtractedText == null || textSkip >= d.ExtractedText.Length
                    ? null
                    : d.ExtractedText.Substring(textSkip, Math.Min(textTake, d.ExtractedText.Length - textSkip))
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (row is null)
        {
            return null;
        }

        var totalLen = row.TotalLength;
        var hasMore = totalLen is { } tl && tl > textSkip + (row.Segment?.Length ?? 0);

        return new PdfDocumentContentDto(
            row.Id,
            row.Status,
            row.Segment,
            totalLen,
            textSkip,
            textTake,
            hasMore,
            row.ProcessingError);
    }

    public Task<PdfDocument?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.PdfDocuments.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
}
