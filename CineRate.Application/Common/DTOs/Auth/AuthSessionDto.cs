namespace CineRate.Application.Common.DTOs.Auth
{
    public class AuthSessionDto
    {
        #region Properties

        public AuthResponseDto AuthResponse { get; set; } = new();

        public string RefreshToken { get; set; } = string.Empty;

        #endregion
    }
}