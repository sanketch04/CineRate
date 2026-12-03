namespace CineRate.Infrastructure.Configuration
{
    public class JwtOptions
    {
        #region Properties

        public const string SectionName = "JwtSettings";

        public string SecretKey { get; set; } = string.Empty;

        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public int ExpiryMinutes { get; set; } = 60;

        #endregion
    }
}