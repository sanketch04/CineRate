using CineRate.Application.Auth.Commands.Login;
using CineRate.Application.Auth.Commands.Logout;
using CineRate.Application.Auth.Commands.RefreshToken;
using CineRate.Application.Authentication.Commands.Login;
using CineRate.Application.Authentication.Commands.Register;
using CineRate.Application.Common.DTOs.Auth;
using MediatR;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace CineRate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        #region Constants

        private const string AccessTokenCookie = "accessToken";
        private const string RefreshTokenCookie = "refreshToken";

        private const string AccessCookiePath = "/";
        private const string RefreshCookiePath = "/api/Auth";

        #endregion

        #region Fields

        private readonly ISender _sender;
        private readonly IAntiforgery _antiforgery;

        #endregion

        #region Ctor

        public AuthController(
            ISender sender,
            IAntiforgery antiforgery)
        {
            _sender = sender;
            _antiforgery = antiforgery;
        }

        #endregion

        #region CSRF Token

        [HttpGet("csrf")]
        [IgnoreAntiforgeryToken]
        public IActionResult GetCsrfToken()
        {
            var tokens = _antiforgery.GetAndStoreTokens(HttpContext);

            return Ok(new
            {
                requestToken = tokens.RequestToken
            });
        }

        #endregion

        #region Register

        [HttpPost("register")]
        public async Task<IActionResult> Register( [FromBody] RegisterRequestDto dto,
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

            SetAuthenticationCookies(result);

            return Ok(MapResponse(result.AuthResponse));
        }

        #endregion

        #region Login

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new LoginCommand
                {
                    Email = dto.Email,
                    Password = dto.Password
                },
                cancellationToken);

            SetAuthenticationCookies(result);

            return Ok(MapResponse(result.AuthResponse));
        }

        #endregion

        #region Refresh Token

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh( CancellationToken cancellationToken)
        {
            if (!Request.Cookies.TryGetValue(
                RefreshTokenCookie, out var refreshToken) ||
                string.IsNullOrWhiteSpace(refreshToken))
            {
                ClearAuthenticationCookies();

                return Unauthorized("Refresh token is missing.");
            }

            var result = await _sender.Send(
                new RefreshTokenCommand
                {
                    RefreshToken = refreshToken
                },
                cancellationToken);

            SetAuthenticationCookies(result);

            return Ok(MapResponse(result.AuthResponse));
        }

        #endregion

        #region Logout

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(
            CancellationToken cancellationToken)
        {
            Request.Cookies.TryGetValue(
                RefreshTokenCookie, out var refreshToken);

            await _sender.Send(
                new LogoutCommand
                {
                    RefreshToken = refreshToken
                },
                cancellationToken);

            ClearAuthenticationCookies();

            return NoContent();
        }

        #endregion

        #region Set Authentication Cookies

        private void SetAuthenticationCookies(AuthSessionDto session)
        {
            var accessCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = new DateTimeOffset(
                    DateTime.SpecifyKind(
                        session.AuthResponse.ExpiresAtUtc,
                        DateTimeKind.Utc)),
                Path = AccessCookiePath,
                IsEssential = true
            };

            var refreshCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                Path = RefreshCookiePath,
                IsEssential = true
            };

            Response.Cookies.Append(
                AccessTokenCookie,
                session.AuthResponse.Token,
                accessCookieOptions);

            Response.Cookies.Append(
                RefreshTokenCookie,
                session.RefreshToken,
                refreshCookieOptions);
        }

        #endregion

        #region Clear Authentication Cookies

        private void ClearAuthenticationCookies()
        {
            var accessCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = AccessCookiePath
            };

            var refreshCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = RefreshCookiePath
            };

            Response.Cookies.Delete(
                AccessTokenCookie,
                accessCookieOptions);

            Response.Cookies.Delete(
                RefreshTokenCookie,
                refreshCookieOptions);

            // Clear the previous cookie path as well.
            Response.Cookies.Delete(
                RefreshTokenCookie,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Path = "/api/auth"
                });
        }

        #endregion

        #region Map Authentication Response

        private static AuthUserResponseDto MapResponse(
            AuthResponseDto response)
        {
            return new AuthUserResponseDto
            {
                UserId = response.UserId,
                UserName = response.UserName,
                DisplayName = response.DisplayName,
                Email = response.Email,
                ProfileImageUrl = response.ProfileImageUrl,
                Role = response.Role,
                ExpiresAtUtc = response.ExpiresAtUtc
            };
        }

        #endregion
    }
}
