using CineRate.Application.Common.DTOs.Auth;
using CineRate.Application.Auth.Commands.Login;
using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;
using MediatR;

namespace CineRate.Application.Authentication.Commands.Login
{
    public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthSessionDto>
    {
        #region Fields

        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IRefreshTokenService _refreshTokenService;

        #endregion

        #region Ctor

        public LoginCommandHandler(
            IUserRepository userRepository,
            IPasswordService passwordService,
            IJwtTokenService jwtTokenService,
            IRefreshTokenRepository refreshTokenRepository,
            IRefreshTokenService refreshTokenService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _jwtTokenService = jwtTokenService;
            _refreshTokenRepository = refreshTokenRepository;
            _refreshTokenService = refreshTokenService;
        }

        #endregion

        #region Handle

        public async Task<AuthSessionDto> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            #region Get User

            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            var email = request.Email.Trim().ToLowerInvariant();

            var user = await _userRepository.GetByEmailAsync(
                email,
                cancellationToken);

            if (user == null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            if (user.Role == null)
            {
                throw new InvalidOperationException(
                    "User role could not be loaded.");
            }

            #endregion

            #region Verify Password

            var isPasswordValid = _passwordService.VerifyPassword(
                user,
                user.PasswordHash,
                request.Password);

            if (!isPasswordValid)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            #endregion

            #region Generate Tokens

            var accessToken = _jwtTokenService.GenerateToken(
                user, out var expiresAtUtc);

            var refreshToken = _refreshTokenService.GenerateRefreshToken();

            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = _refreshTokenService.HashToken(refreshToken),
                CreatedAtUtc = DateTime.UtcNow,
                ExpiresAtUtc = DateTime.UtcNow.AddDays(7)
            };

            await _refreshTokenRepository.AddAsync(
                refreshTokenEntity, cancellationToken);

            #endregion

            #region Return Response

            return new AuthSessionDto
            {
                RefreshToken = refreshToken,

                AuthResponse = new AuthResponseDto
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    DisplayName = user.DisplayName,
                    Email = user.Email,
                    ProfileImageUrl = user.ProfileImageUrl,
                    Role = user.Role.Name,
                    Token = accessToken,
                    ExpiresAtUtc = expiresAtUtc
                }
            };

            #endregion
        }

        #endregion
    }
}
