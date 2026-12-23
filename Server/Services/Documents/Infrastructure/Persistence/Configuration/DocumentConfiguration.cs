using AI.EHR.Documents.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AI.EHR.Documents.Infrastructure.Persistence.Configurations;

public class DocumentConfiguration
    : IEntityTypeConfiguration<Document>
{
    public void Configure(
        EntityTypeBuilder<Document> builder)
    {
        // Table name and database constraint
        builder.ToTable("Documents", table =>
        {
            table.HasCheckConstraint(
                "CK_Documents_FileSize",
                "[FileSizeBytes] > 0");
        });

        // Primary key
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .ValueGeneratedNever();

        // File metadata
        builder.Property(d => d.OriginalFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(d => d.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.StorageKey)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(d => d.FileSizeBytes)
            .IsRequired();

        // Document enums
        builder.Property(d => d.RequestedType)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.Property(d => d.DetectedType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(d => d.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(d => d.Source)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        // Optional patient and intake context
        builder.Property(d => d.RequestedPatientId)
            .HasMaxLength(100);

        builder.Property(d => d.RequestedAppointmentId)
            .HasMaxLength(100);

        builder.Property(d => d.IntakeSessionId)
            .HasMaxLength(100);

        // Audit information
        builder.Property(d => d.UploadedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.CreatedAtUtc)
            .IsRequired();

        // Indexes
        builder.HasIndex(d => d.StorageKey)
            .IsUnique();

        builder.HasIndex(d => d.Status);

        builder.HasIndex(d => d.RequestedPatientId);

        builder.HasIndex(d => d.CreatedAtUtc);
    }
}