
namespace CineRate.Domain.Entities
{
    public class RefreshToken : BaseEntity
    {
        #region Properties

        public int UserId { get; set; }

        public string TokenHash { get; set; } = string.Empty;

        public DateTime ExpiresAtUtc { get; set; }

        public DateTime? RevokedAtUtc { get; set; }

        public string? ReplacedByTokenHash { get; set; }

        #endregion

        #region Navigation Properties

        public ApplicationUser User { get; set; } = null!;

        #endregion
    }
}
