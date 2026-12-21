using Microsoft.EntityFrameworkCore;

namespace Authentication.Models;

public sealed class AuthenticationDbContext(DbContextOptions<AuthenticationDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<ExternalLogin> ExternalLogins => Set<ExternalLogin>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.Id);
            entity.Property(user => user.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.LastName).HasMaxLength(100).IsRequired();
            entity.Property(user => user.Email).HasMaxLength(255).IsRequired();
            entity.Property(user => user.PasswordHash).HasMaxLength(500);
            entity.Property(user => user.Role).HasMaxLength(30).IsRequired();
            entity.Property(user => user.IsActive).HasDefaultValue(true);
            entity.Property(user => user.CreatedAt).HasColumnType("datetime2");
            entity.Property(user => user.UpdatedAt).HasColumnType("datetime2");
            entity.HasIndex(user => user.Email).IsUnique();
        });

        modelBuilder.Entity<ExternalLogin>(entity =>
        {
            entity.ToTable("ExternalLogins");
            entity.HasKey(login => login.Id);
            entity.Property(login => login.Provider).HasMaxLength(50).IsRequired();
            entity.Property(login => login.ProviderUserId).HasMaxLength(255).IsRequired();
            entity.Property(login => login.ProviderEmail).HasMaxLength(255);
            entity.Property(login => login.CreatedAt).HasColumnType("datetime2");
            entity.HasIndex(login => new { login.Provider, login.ProviderUserId }).IsUnique();
            entity.HasOne(login => login.User)
                .WithMany(user => user.ExternalLogins)
                .HasForeignKey(login => login.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshTokens");
            entity.HasKey(token => token.Id);
            entity.Property(token => token.TokenHash).HasMaxLength(500).IsRequired();
            entity.Property(token => token.ExpiresAt).HasColumnType("datetime2");
            entity.Property(token => token.CreatedAt).HasColumnType("datetime2");
            entity.Property(token => token.RevokedAt).HasColumnType("datetime2");
            entity.HasIndex(token => token.TokenHash).IsUnique();
            entity.HasOne(token => token.User)
                .WithMany(user => user.RefreshTokens)
                .HasForeignKey(token => token.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(token => token.ReplacedByToken)
                .WithMany()
                .HasForeignKey(token => token.ReplacedByTokenId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}