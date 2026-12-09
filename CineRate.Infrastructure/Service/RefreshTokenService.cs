
using System.Security.Cryptography;
using System.Text;

using CineRate.Application.Common.Interfaces;

namespace CineRate.Infrastructure.Services
{
    public class RefreshTokenService : IRefreshTokenService
    {
        #region Generate Refresh Token

        public string GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(64);

            return Convert.ToBase64String(randomBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .TrimEnd('=');
        }

        #endregion

        #region Hash Refresh Token

        public string HashToken(string token)
        {
            var tokenBytes = Encoding.UTF8.GetBytes(token);

            var hashBytes = SHA256.HashData(tokenBytes);

            return Convert.ToHexString(hashBytes);
        }


        #endregion
    }
}
