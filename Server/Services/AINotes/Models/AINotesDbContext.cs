
using Microsoft.EntityFrameworkCore;

namespace AINotes.Models;

public class AINotesDbContext : DbContext
{
    public AINotesDbContext(
        DbContextOptions<AINotesDbContext> options)
        : base(options)
    {
    }

    // Database tables
    public DbSet<NoteTemplate> NoteTemplates { get; set; }

    public DbSet<ClinicalNote> ClinicalNotes { get; set; }

    public DbSet<NoteVersion> NoteVersions { get; set; }

    public DbSet<SourceReference> SourceReferences { get; set; }

    public DbSet<PendingChartEntry> PendingChartEntries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // NoteTemplates
        modelBuilder.Entity<NoteTemplate>(entity =>
        {
            entity.ToTable("NoteTemplates");

            entity.HasKey(e => e.TemplateId);

            entity.HasIndex(e => new
            {
                e.TemplateName,
                e.TemplateVersion
            }).IsUnique();

            entity.Property(e => e.TemplateName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(e => e.TemplateDescription)
                .HasMaxLength(500);

            entity.HasCheckConstraint(
                "CK_NoteTemplates_TemplateSchema_JSON",
                "ISJSON([TemplateSchema]) = 1");

            entity.HasCheckConstraint(
                "CK_NoteTemplates_TemplateMapping_JSON",
                "ISJSON([TemplateMapping]) = 1");
        });

        // ClinicalNotes
        modelBuilder.Entity<ClinicalNote>(entity =>
        {
            entity.ToTable("ClinicalNotes");

            entity.HasKey(e => e.NoteId);

            entity.HasIndex(e => e.EncounterId)
                .IsUnique();

            entity.Property(e => e.EncounterId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.PatientId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.NoteStatus)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.ReviewedBy)
                .HasMaxLength(100);

            entity.Property(e => e.SignedBy)
                .HasMaxLength(100);

            entity.Property(e => e.RowVersion)
                .IsRowVersion();

            entity.HasCheckConstraint(
                "CK_ClinicalNotes_NoteContent_JSON",
                "[NoteContent] IS NULL OR ISJSON([NoteContent]) = 1");

            entity.HasCheckConstraint(
                "CK_ClinicalNotes_NoteStatus",
                "[NoteStatus] IN ('Draft', 'InReview', 'Signed')");

            entity.HasOne(e => e.Template)
                .WithMany()
                .HasForeignKey(e => e.TemplateId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // NoteVersions
        modelBuilder.Entity<NoteVersion>(entity =>
        {
            entity.ToTable("NoteVersions");

            entity.HasKey(e => e.VersionId);

            entity.HasIndex(e => new
            {
                e.NoteId,
                e.VersionNumber
            }).IsUnique();

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsRequired();

            entity.HasCheckConstraint(
                "CK_NoteVersions_NoteContent_JSON",
                "ISJSON([NoteContent]) = 1");

            entity.HasOne(e => e.ClinicalNote)
                .WithMany(e => e.Versions)
                .HasForeignKey(e => e.NoteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.NoteId)
                .HasFilter("[IsSignedVersion] = 1")
                .IsUnique()
                .HasDatabaseName("UX_NoteVersions_OneSignedVersion");
        });

        // SourceReferences
        modelBuilder.Entity<SourceReference>(entity =>
        {
            entity.ToTable("SourceReferences");

            entity.HasKey(e => e.SourceReferenceId);

            entity.Property(e => e.FactId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.SectionName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.SourceType)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.SourceRecordId)
                .HasMaxLength(100);

            entity.Property(e => e.TranscriptSegmentId)
                .HasMaxLength(100);

            entity.Property(e => e.Speaker)
                .HasMaxLength(50);

            entity.Property(e => e.Confidence)
                .HasPrecision(4, 3);

            entity.HasCheckConstraint(
                "CK_SourceReferences_SourceType",
                "[SourceType] IN ('Transcript', 'Chart')");

            entity.HasOne(e => e.NoteVersion)
                .WithMany(e => e.SourceReferences)
                .HasForeignKey(e => e.VersionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // PendingChartEntries
        modelBuilder.Entity<PendingChartEntry>(entity =>
        {
            entity.ToTable("PendingChartEntries");

            entity.HasKey(e => e.EntryId);

            entity.Property(e => e.PatientId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.EntryType)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.SourceModule)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.SourceReference)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(e => e.ReviewStatus)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(e => e.ReviewedBy)
                .HasMaxLength(100);

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.Confidence)
                .HasPrecision(4, 3);

            entity.Property(e => e.RowVersion)
                .IsRowVersion();

            entity.HasCheckConstraint(
                "CK_PendingChartEntries_ReviewStatus",
                "[ReviewStatus] IN ('Pending', 'Accepted', 'Rejected')");

            entity.HasOne(e => e.ClinicalNote)
                .WithMany(e => e.PendingChartEntries)
                .HasForeignKey(e => e.NoteId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
