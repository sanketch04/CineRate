using CineRate.Application.Authentication.Commands.Login;
using CineRate.Application.Authentication.Commands.Register;
using CineRate.Application.Common.DTOs.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CineRate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        #region Fields

        private readonly ISender _sender;

        #endregion

        #region Ctor

        public AuthController(ISender sender)
        {
            _sender = sender;
        }

        #endregion

        #region Register

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequestDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new RegisterCommand
                {
                    UserName = dto.UserName,
                    Email = dto.Email,
                    DisplayName = dto.DisplayName,
                    Password = dto.Password
                },
                cancellationToken);

            return Ok(result);
        }

        #endregion

        #region Login

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequestDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new LoginCommand
                {
                    Email = dto.Email,
                    Password = dto.Password
                },
                cancellationToken);

            return Ok(result);
        }

        #endregion
    }
}