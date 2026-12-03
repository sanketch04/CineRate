using CineRate.Application.Common.DTOs.Auth;
using MediatR;

namespace CineRate.Application.Authentication.Commands.Login
{
    public class LoginCommand : IRequest<AuthResponseDto>
    {
        #region Properties

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        #endregion
    }
}