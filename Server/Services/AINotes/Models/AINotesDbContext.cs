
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
    public DbSet<NoteSection> NoteSections { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);


    
        modelBuilder.Entity<NoteTemplate>(entity =>
        {
            entity.ToTable("NoteTemplates", table =>
            {
                table.HasCheckConstraint(
                    "CK_NoteTemplates_TemplateSchema_JSON",
                    "ISJSON([TemplateSchema]) = 1");

                table.HasCheckConstraint(
                    "CK_NoteTemplates_TemplateMapping_JSON",
                    "ISJSON([TemplateMapping]) = 1");
            });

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

            entity.Property(e => e.TemplateSchema)
                .IsRequired();

            entity.Property(e => e.TemplateMapping)
                .IsRequired();
        });


 
        modelBuilder.Entity<ClinicalNote>(entity =>
        {
            entity.ToTable("ClinicalNotes", table =>
            {
                
                table.HasCheckConstraint(
                    "CK_ClinicalNotes_NoteStatus",
                    "[NoteStatus] IN ('Draft', 'InReview', 'Signed')");
            });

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

            entity.HasOne(e => e.Template)
                .WithMany()
                .HasForeignKey(e => e.TemplateId)
                .OnDelete(DeleteBehavior.Restrict);
        });

            modelBuilder.Entity<NoteSection>(entity =>
        {
            entity.ToTable("NoteSections", table =>
            {
                table.HasCheckConstraint(
                    "CK_NoteSections_DisplayOrder",
                    "[DisplayOrder] >= 1");
            });

            entity.HasKey(s => s.SectionId);

            entity.Property(s => s.SectionName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(s => s.SectionContent)
                .HasColumnType("nvarchar(max)");

            entity.Property(s => s.DisplayOrder)
                .IsRequired();

            entity.HasIndex(s => new { s.NoteId, s.SectionName })
                .IsUnique();

            entity.HasOne(s => s.ClinicalNote)
                .WithMany(n => n.Sections)   
                .HasForeignKey(s => s.NoteId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<NoteVersion>(entity =>
        {
            entity.ToTable("NoteVersions", table =>
            {
                table.HasCheckConstraint(
                    "CK_NoteVersions_NoteContent_JSON",
                    "ISJSON([NoteContent]) = 1");
            });

            entity.HasKey(e => e.VersionId);

            entity.HasIndex(e => new
            {
                e.NoteId,
                e.VersionNumber
            }).IsUnique();

            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(e => e.NoteContent)
                .IsRequired();

            entity.HasOne(e => e.ClinicalNote)
                .WithMany(e => e.Versions)
                .HasForeignKey(e => e.NoteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Only one signed version per note
            entity.HasIndex(e => e.NoteId)
                .HasFilter("[IsSignedVersion] = 1")
                .IsUnique()
                .HasDatabaseName("UX_NoteVersions_OneSignedVersion");
        });


        modelBuilder.Entity<SourceReference>(entity =>
        {
            entity.ToTable("SourceReferences", table =>
            {
                table.HasCheckConstraint(
                    "CK_SourceReferences_SourceType",
                    "[SourceType] IN ('Transcript', 'Chart')");

                table.HasCheckConstraint(
                    "CK_SourceReferences_Confidence",
                    "[Confidence] IS NULL OR [Confidence] BETWEEN 0 AND 1");

                table.HasCheckConstraint(
                    "CK_SourceReferences_Timestamps",
                    "([StartMs] IS NULL OR [StartMs] >= 0) AND " +
                    "([EndMs] IS NULL OR [EndMs] >= 0) AND " +
                    "([StartMs] IS NULL OR [EndMs] IS NULL OR [EndMs] >= [StartMs])");
            });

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

            entity.HasOne(e => e.NoteVersion)
                .WithMany(e => e.SourceReferences)
                .HasForeignKey(e => e.VersionId)
                .OnDelete(DeleteBehavior.Restrict);
        });



        modelBuilder.Entity<PendingChartEntry>(entity =>
        {
            entity.ToTable("PendingChartEntries", table =>
            {
                table.HasCheckConstraint(
                    "CK_PendingChartEntries_EntryData_JSON",
                    "ISJSON([EntryData]) = 1");

                table.HasCheckConstraint(
                    "CK_PendingChartEntries_EditedData_JSON",
                    "[EditedData] IS NULL OR ISJSON([EditedData]) = 1");

                table.HasCheckConstraint(
                    "CK_PendingChartEntries_ReviewStatus",
                    "[ReviewStatus] IN ('Pending', 'Accepted', 'Rejected')");

                table.HasCheckConstraint(
                    "CK_PendingChartEntries_Confidence",
                    "[Confidence] IS NULL OR [Confidence] BETWEEN 0 AND 1");
            });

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

            entity.HasOne(e => e.ClinicalNote)
                .WithMany(e => e.PendingChartEntries)
                .HasForeignKey(e => e.NoteId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
