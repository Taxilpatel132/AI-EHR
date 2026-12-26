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

            entity.HasData(new AudioFile
            {
                Id = Guid.Parse("7b80c3f2-0cc9-4e77-9bf5-5fbb7e15d6a1"),
                EncounterId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                StorageKey = "seed/demo-only/sample-audio.wav",
                FileName = "sample-audio.wav",
                Format = "WAV",
                FileSizeBytes = 1024,
                DurationSeconds = 1.00m,
                ConsentGiven = false,
                ConsentAt = null,
                CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        });
    }
}
