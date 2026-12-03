using CineRate.Application.Common.DTOs.Auth;
using CineRate.Application.Common.Interfaces;
using MediatR;

namespace CineRate.Application.Authentication.Commands.Login
{
    public class LoginCommandHandler
        : IRequestHandler<LoginCommand, AuthResponseDto>
    {
        #region Fields

        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtTokenService _jwtTokenService;

        #endregion

        #region Ctor

        public LoginCommandHandler(
            IUserRepository userRepository,
            IPasswordService passwordService,
            IJwtTokenService jwtTokenService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _jwtTokenService = jwtTokenService;
        }

        #endregion

        #region Handle

        public async Task<AuthResponseDto> Handle(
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

            #region Generate JWT

            var token = _jwtTokenService.GenerateToken(
                user,
                out var expiresAtUtc);

            #endregion

            #region Response

            return new AuthResponseDto
            {
                UserId = user.Id,
                UserName = user.UserName,
                DisplayName = user.DisplayName,
                Email = user.Email,
                ProfileImageUrl = user.ProfileImageUrl,
                Token = token,
                ExpiresAtUtc = expiresAtUtc
            };

            #endregion
        }

        #endregion
    }
}