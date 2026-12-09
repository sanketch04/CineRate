
using MediatR;

namespace CineRate.Application.Auth.Commands.Logout
{
    public class LogoutCommand : IRequest<Unit>
    {
        #region Properties

        public string? RefreshToken { get; set; }

        #endregion
    }
}
