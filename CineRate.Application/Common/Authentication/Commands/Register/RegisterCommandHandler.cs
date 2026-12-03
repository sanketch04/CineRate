using CineRate.Application.Common.DTOs.Auth;
using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;
using MediatR;

namespace CineRate.Application.Authentication.Commands.Register
{
    public class RegisterCommandHandler
        : IRequestHandler<RegisterCommand, AuthResponseDto>
    {
        #region Fields

        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtTokenService _jwtTokenService;

        #endregion

        #region Ctor

        public RegisterCommandHandler(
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
                email,
                cancellationToken);

            if (existingEmail != null)
            {
                throw new InvalidOperationException(
                    "Email is already registered.");
            }

            var existingUserName =
                await _userRepository.GetByUserNameAsync(
                    userName,
                    cancellationToken);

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
                DisplayName = request.DisplayName.Trim()
            };

            user.PasswordHash = _passwordService.HashPassword(
                user,
                request.Password);

            await _userRepository.AddAsync(
                user,
                cancellationToken);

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