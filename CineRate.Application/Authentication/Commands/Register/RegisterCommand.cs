using CineRate.Application.Common.DTOs.Auth;
using MediatR;

namespace CineRate.Application.Authentication.Commands.Register
{
    public class RegisterCommand : IRequest<AuthResponseDto>
    {
        #region Properties

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        #endregion
    }
}