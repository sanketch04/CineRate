namespace CineRate.Application.Common.DTOs.Auth
{
    public class RegisterRequestDto
    {
        #region Properties

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        #endregion
    }
}