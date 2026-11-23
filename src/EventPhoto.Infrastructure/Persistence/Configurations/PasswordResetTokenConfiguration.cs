using EventPhoto.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventPhoto.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core fluent configuration for the <see cref="PasswordResetToken"/> entity.
/// </summary>
public sealed class PasswordResetTokenConfiguration : IEntityTypeConfiguration<PasswordResetToken>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PasswordResetToken> builder)
    {
        builder.ToTable("password_reset_tokens");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(t => t.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(t => t.TokenHash)
            .HasColumnName("token_hash")
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(t => t.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(t => t.ExpiresAtUtc)
            .HasColumnName("expires_at_utc")
            .IsRequired();

        builder.Property(t => t.UsedAtUtc)
            .HasColumnName("used_at_utc");

        builder.Property(t => t.RevokedAtUtc)
            .HasColumnName("revoked_at_utc");

        builder.Property(t => t.RevocationReason)
            .HasColumnName("revocation_reason")
            .HasMaxLength(64);

        builder.Property(t => t.RequestedFromIp)
            .HasColumnName("requested_from_ip")
            .HasMaxLength(64);

        builder.Property(t => t.RequestedUserAgent)
            .HasColumnName("requested_user_agent")
            .HasMaxLength(512);

        builder.Property(t => t.CreatedBySystem)
            .HasColumnName("created_by_system")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Ignore(t => t.IsActive);

        builder.Property(t => t.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(t => t.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired();

        // One lookup path only — by hash. Unique guarantees no collision (astronomically
        // unlikely with a 256-bit source value, but enforced at the DB level regardless).
        builder.HasIndex(t => t.TokenHash).IsUnique();

        // Supports GetActiveTokensForUserAsync and the future cleanup job's retention scan.
        builder.HasIndex(t => new { t.UserId, t.UsedAtUtc, t.ExpiresAtUtc });

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // PostgreSQL optimistic concurrency: EF Core tracks the system `xmin` column as a
        // shadow concurrency token. No CLR property needed. A concurrent UPDATE between this
        // row's read and write causes DbUpdateConcurrencyException on SaveChanges — the
        // mechanism behind atomic, replay-proof token consumption (Feature #2).
        builder.UseXminAsConcurrencyToken();
    }
}
