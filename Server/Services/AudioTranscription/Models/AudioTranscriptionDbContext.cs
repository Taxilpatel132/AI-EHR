using Microsoft.EntityFrameworkCore;

namespace AudioTranscription.Models;

public sealed class AudioTranscriptionDbContext(DbContextOptions<AudioTranscriptionDbContext> options)
    : DbContext(options)
{
    public DbSet<AudioFile> AudioFiles => Set<AudioFile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AudioFile>(entity =>
        {
            entity.ToTable("AudioFiles", table =>
            {
                table.HasCheckConstraint("CK_AudioFiles_FileSizeBytes", "[FileSizeBytes] >= 0");
                table.HasCheckConstraint("CK_AudioFiles_DurationSeconds", "[DurationSeconds] >= 0");
                table.HasCheckConstraint(
                    "CK_AudioFiles_Consent",
                    "[ConsentGiven] = 0 OR [ConsentAt] IS NOT NULL");
            });

            entity.HasKey(audioFile => audioFile.Id);
            entity.Property(audioFile => audioFile.Id).HasDefaultValueSql("NEWID()");
            entity.Property(audioFile => audioFile.StorageKey).HasMaxLength(500).IsRequired();
            entity.Property(audioFile => audioFile.FileName).HasMaxLength(255).IsRequired();
            entity.Property(audioFile => audioFile.Format).HasMaxLength(20).IsRequired();
            entity.Property(audioFile => audioFile.FileSizeBytes).IsRequired();
            entity.Property(audioFile => audioFile.DurationSeconds).HasPrecision(10, 2).IsRequired();
            entity.Property(audioFile => audioFile.ConsentGiven).IsRequired();
            entity.Property(audioFile => audioFile.ConsentAt).HasColumnType("datetime2");
            entity.Property(audioFile => audioFile.CreatedAt)
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");
        });
    }
}
