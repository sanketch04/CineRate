
using CineRate.Application.Common.DTOs.Auth;
using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;
using MediatR;

namespace CineRate.Application.Authentication.Commands.Register
{
    public class RegisterCommandHandler
        : IRequestHandler<RegisterCommand, AuthSessionDto>
    {
        #region Constants

        private const int DefaultUserRoleId = 2;

        #endregion

        #region Fields

        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IRefreshTokenService _refreshTokenService;

        #endregion

        #region Ctor

        public RegisterCommandHandler(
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
            RegisterCommand request,
            CancellationToken cancellationToken)
        {
            #region Validation

            if (string.IsNullOrWhiteSpace(request.UserName) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.DisplayName) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ArgumentException(
                    "All registration fields are required.");
            }

            if (request.Password.Length < 8)
            {
                throw new ArgumentException(
                    "Password must contain at least 8 characters.");
            }

            var email = request.Email.Trim().ToLowerInvariant();
            var userName = request.UserName.Trim();

            #endregion

            #region Check Existing User

            var existingEmail = await _userRepository.GetByEmailAsync(
                email, cancellationToken);

            if (existingEmail != null)
            {
                throw new InvalidOperationException(
                    "Email is already registered.");
            }

            var existingUserName = await _userRepository.GetByUserNameAsync(
                userName, cancellationToken);

            if (existingUserName != null)
            {
                throw new InvalidOperationException(
                    "Username is already taken.");
            }

            #endregion

            #region Create User

            var user = new ApplicationUser
            {
                UserName = userName,
                Email = email,
                DisplayName = request.DisplayName.Trim(),
                RoleId = DefaultUserRoleId
            };

            user.PasswordHash = _passwordService.HashPassword(
                user, request.Password);

            await _userRepository.AddAsync(user, cancellationToken);

            #endregion

            #region Get Registered User

            var registeredUser = await _userRepository.GetByEmailAsync(
                email, cancellationToken);

            if (registeredUser == null || registeredUser.Role == null)
            {
                throw new InvalidOperationException(
                    "Unable to retrieve registered user and role.");
            }

            #endregion

            #region Generate Tokens

            var accessToken = _jwtTokenService.GenerateToken(
                registeredUser, out var expiresAtUtc);

            var refreshToken = _refreshTokenService.GenerateRefreshToken();

            var refreshTokenEntity = new RefreshToken
            {
                UserId = registeredUser.Id,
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
                    UserId = registeredUser.Id,
                    UserName = registeredUser.UserName,
                    DisplayName = registeredUser.DisplayName,
                    Email = registeredUser.Email,
                    ProfileImageUrl = registeredUser.ProfileImageUrl,
                    Role = registeredUser.Role.Name,
                    Token = accessToken,
                    ExpiresAtUtc = expiresAtUtc
                }
            };

            #endregion
        }

        #endregion
    }
}
