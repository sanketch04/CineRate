using CineRate.Domain.Entities;

namespace CineRate.Application.Common.Interfaces
{
    public interface IJwtTokenService
    {
        #region Generate Token

        string GenerateToken(
            ApplicationUser user,
            out DateTime expiresAtUtc);

        #endregion
    }
}