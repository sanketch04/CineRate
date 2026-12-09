using CineRate.Application.Common.DTOs.Auth;
using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;
using MediatR;

namespace CineRate.Application.Auth.Commands.RefreshToken
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthSessionDto>
    {
        #region Fields

        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IJwtTokenService _jwtTokenService;

        #endregion

        #region Ctor

        public RefreshTokenCommandHandler(
            IRefreshTokenRepository refreshTokenRepository,
            IRefreshTokenService refreshTokenService,
            IJwtTokenService jwtTokenService)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _refreshTokenService = refreshTokenService;
            _jwtTokenService = jwtTokenService;
        }

        #endregion

        #region Handle

        public async Task<AuthSessionDto> Handle(
            RefreshTokenCommand request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                throw new UnauthorizedAccessException("Refresh token is missing.");
            }

            // Hash the incoming token before database lookup.
            var tokenHash = _refreshTokenService.HashToken(request.RefreshToken);

            var existingToken = await _refreshTokenRepository
                .GetByTokenHashAsync(tokenHash, cancellationToken);

            if (existingToken == null ||
                existingToken.RevokedAtUtc != null ||
                existingToken.ExpiresAtUtc <= DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("Invalid or expired refresh token.");
            }

            // Generate a replacement refresh token.
            var newRefreshToken = _refreshTokenService.GenerateRefreshToken();

            var newRefreshTokenEntity = new Domain.Entities.RefreshToken
            {
                UserId = existingToken.UserId,
                TokenHash = _refreshTokenService.HashToken(newRefreshToken),
                CreatedAtUtc = DateTime.UtcNow,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(7)
            };

            // Revoke the old refresh token.
            existingToken.RevokedAtUtc = DateTime.UtcNow;
            existingToken.ReplacedByTokenHash = newRefreshTokenEntity.TokenHash;

            await _refreshTokenRepository.RotateAsync(
                    existingToken,
                    newRefreshTokenEntity,
                    cancellationToken);

            // Generate a new access token.
            var accessToken = _jwtTokenService.GenerateToken(
                existingToken.User, out var expiresAtUtc);

            return new AuthSessionDto
            {
                RefreshToken = newRefreshToken,

                AuthResponse = new AuthResponseDto
                {
                    UserId = existingToken.User.Id,
                    UserName = existingToken.User.UserName,
                    DisplayName = existingToken.User.DisplayName,
                    Email = existingToken.User.Email,
                    ProfileImageUrl = existingToken.User.ProfileImageUrl,
                    Role = existingToken.User.Role.Name,
                    Token = accessToken,
                    ExpiresAtUtc = expiresAtUtc
                }
            };
        }

        #endregion
    }
}