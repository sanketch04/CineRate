
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;
using CineRate.Infrastructure.Configuration;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CineRate.Infrastructure.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        #region Fields

        private readonly JwtOptions _jwtOptions;

        #endregion

        #region Ctor

        public JwtTokenService(IOptions<JwtOptions> jwtOptions)
        {
            _jwtOptions = jwtOptions.Value;
        }

        #endregion

        #region Generate Token

        public string GenerateToken(
            ApplicationUser user,
            out DateTime expiresAtUtc)
        {
            if (user.Role == null)
            {
                throw new InvalidOperationException(
                    "User role is not loaded.");
            }

            var secretKey = Encoding.UTF8.GetBytes(
                _jwtOptions.SecretKey);

            var securityKey = new SymmetricSecurityKey(secretKey);

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    user.UserName),

                new Claim(
                    ClaimTypes.Email,
                    user.Email),

                new Claim(
                    "DisplayName",
                    user.DisplayName),

                new Claim(
                    ClaimTypes.Role,
                    user.Role.Name)
            };

            expiresAtUtc = DateTime.UtcNow.AddMinutes(
                _jwtOptions.ExpiryMinutes);

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                expires: expiresAtUtc,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }

        #endregion
    }
}
