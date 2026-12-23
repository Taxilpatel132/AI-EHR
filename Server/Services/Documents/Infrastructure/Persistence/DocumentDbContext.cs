using AI.EHR.Documents.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AI.EHR.Documents.Infrastructure.Persistence;

public class DocumentsDbContext : DbContext
{
    public DocumentsDbContext(
        DbContextOptions<DocumentsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("docs");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(DocumentsDbContext).Assembly);
    }
}