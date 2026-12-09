
using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;
using CineRate.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CineRate.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        #region Fields

        private readonly CineRateDbContext _context;

        #endregion

        #region Ctor

        public RefreshTokenRepository(CineRateDbContext context)
        {
            _context = context;
        }

        #endregion

        #region Get By Token Hash

        public async Task<RefreshToken?> GetByTokenHashAsync(
            string tokenHash,
            CancellationToken cancellationToken)
        {
            return await _context.RefreshTokens
                .Include(token => token.User)
                    .ThenInclude(user => user.Role)
                .FirstOrDefaultAsync(
                    token => token.TokenHash == tokenHash,
                    cancellationToken);
        }

        #endregion

        #region Add Refresh Token

        public async Task<RefreshToken> AddAsync(
            RefreshToken refreshToken,
            CancellationToken cancellationToken)
        {
            await _context.RefreshTokens.AddAsync(
                refreshToken,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return refreshToken;
        }

        #endregion

        #region Update Refresh Token

        public async Task UpdateAsync(
            RefreshToken refreshToken,
            CancellationToken cancellationToken)
        {
            _context.RefreshTokens.Update(refreshToken);

            await _context.SaveChangesAsync(cancellationToken);
        }

        #region Rotate Refresh Token

        public async Task RotateAsync(
            RefreshToken existingToken,
            RefreshToken newToken,
            CancellationToken cancellationToken)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                existingToken.RevokedAtUtc = DateTime.UtcNow;
                existingToken.ReplacedByTokenHash = newToken.TokenHash;

                await _context.RefreshTokens.AddAsync(
                    newToken, cancellationToken);

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        #endregion

        #endregion
    }
}
