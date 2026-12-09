using CineRate.Application.Common.DTOs.Auth;
using MediatR;

namespace CineRate.Application.Auth.Commands.RefreshToken
{
    public class RefreshTokenCommand : IRequest<AuthSessionDto>
    {
        #region Properties

        public string RefreshToken { get; set; } = string.Empty;

        #endregion
    }
}