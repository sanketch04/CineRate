
using CineRate.Application.Common.Interfaces;
using MediatR;

namespace CineRate.Application.Auth.Commands.Logout
{
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Unit>
    {
        #region Fields

        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IRefreshTokenService _refreshTokenService;

        #endregion

        #region Ctor

        public LogoutCommandHandler(
            IRefreshTokenRepository refreshTokenRepository,
            IRefreshTokenService refreshTokenService)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _refreshTokenService = refreshTokenService;
        }

        #endregion

        #region Handle

        public async Task<Unit> Handle(
            LogoutCommand request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return Unit.Value;
            }

            // Hash the incoming refresh token.
            var tokenHash = _refreshTokenService.HashToken(
                request.RefreshToken);

            // Find the refresh token in the database.
            var existingToken = await _refreshTokenRepository
                .GetByTokenHashAsync(tokenHash, cancellationToken);

            // Revoke the token if it exists and is not already revoked.
            if (existingToken != null &&
                existingToken.RevokedAtUtc == null)
            {
                existingToken.RevokedAtUtc = DateTime.UtcNow;

                await _refreshTokenRepository.UpdateAsync(
                    existingToken,
                    cancellationToken);
            }

            return Unit.Value;
        }

        #endregion
    }
}
