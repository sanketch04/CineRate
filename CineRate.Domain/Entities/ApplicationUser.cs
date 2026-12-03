namespace CineRate.Domain.Entities
{
    public class ApplicationUser : BaseEntity
    {
        #region Properties

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string? ProfileImageUrl { get; set; }

        public string PasswordHash { get; set; } = string.Empty;

        #endregion

        #region Navigation Properties

        public ICollection<MovieReview> MovieReviews { get; set; }
            = new List<MovieReview>();

        #endregion
    }
}