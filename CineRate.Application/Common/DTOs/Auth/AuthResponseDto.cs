namespace CineRate.Application.Common.DTOs.Auth
{
    public class AuthResponseDto
    {
        #region Properties

        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? ProfileImageUrl { get; set; }

        public string Token { get; set; } = string.Empty;

        public string Role { get; set; } = "User";
        public DateTime ExpiresAtUtc { get; set; }

        #endregion
    }
}