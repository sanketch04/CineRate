using CineRate.Application.Common.DTOs.Auth;
using MediatR;

namespace CineRate.Application.Auth.Commands.Login
{
    public class LoginCommand : IRequest<AuthSessionDto>
    {
        #region Properties

        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        #endregion
    }
}