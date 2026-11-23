using EventPhoto.Domain.Entities;
using EventPhoto.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventPhoto.Infrastructure.Persistence.Repositories;

/// <summary>
/// PostgreSQL-backed implementation of <see cref="IPasswordResetTokenRepository"/>.
/// </summary>
public sealed class PasswordResetTokenRepository(AppDbContext context) : IPasswordResetTokenRepository
{
    /// <inheritdoc />
    public async Task AddAsync(PasswordResetToken token, CancellationToken cancellationToken = default)
        => await context.PasswordResetTokens.AddAsync(token, cancellationToken);

    /// <inheritdoc />
    public Task<PasswordResetToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
        => context.PasswordResetTokens.FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

    /// <inheritdoc />
    public Task<List<PasswordResetToken>> GetActiveTokensForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        return context.PasswordResetTokens
            .Where(t => t.UserId == userId && t.UsedAtUtc == null && t.RevokedAtUtc == null && t.ExpiresAtUtc > now)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task UpdateAsync(PasswordResetToken token, CancellationToken cancellationToken = default)
    {
        context.PasswordResetTokens.Update(token);
        return Task.CompletedTask;
    }
}
