using Microsoft.EntityFrameworkCore;
using PdfProcessing.Domain.Entities;

namespace PdfProcessing.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<PdfDocument> PdfDocuments => Set<PdfDocument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<PdfDocument>();
        entity.ToTable("pdf_documents");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.OriginalFileName).HasMaxLength(512).IsRequired();
        entity.Property(e => e.StoragePath).HasMaxLength(2048).IsRequired();
        entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(32);
        entity.Property(e => e.ExtractedText);
        entity.Property(e => e.ProcessingError).HasMaxLength(4000);
        entity.Property(e => e.CreatedAtUtc).IsRequired();
        entity.Property(e => e.UpdatedAtUtc).IsRequired();
        entity.HasIndex(e => e.CreatedAtUtc);
    }
}
