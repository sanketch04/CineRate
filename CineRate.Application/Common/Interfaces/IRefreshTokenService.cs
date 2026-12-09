
namespace CineRate.Application.Common.Interfaces
{
    public interface IRefreshTokenService
    {
        #region Generate Refresh Token

        string GenerateRefreshToken();

        #endregion

        #region Hash Refresh Token

        string HashToken(string token);

        #endregion
    }
}
