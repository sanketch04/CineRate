
using CineRate.Domain.Entities;

namespace CineRate.Application.Common.Interfaces
{
    public interface IRefreshTokenRepository
    {
        #region Get Refresh Token

        Task<RefreshToken?> GetByTokenHashAsync(
            string tokenHash,
            CancellationToken cancellationToken);

        #endregion

        #region Create Refresh Token

        Task<RefreshToken> AddAsync(
            RefreshToken refreshToken,
            CancellationToken cancellationToken);

        #endregion

        #region Update Refresh Token

        Task UpdateAsync(
            RefreshToken refreshToken,
            CancellationToken cancellationToken);

        #region Rotate Refresh Token

        Task RotateAsync(
            RefreshToken existingToken,
            RefreshToken newToken,
            CancellationToken cancellationToken);

        #endregion
        #endregion
    }
}
