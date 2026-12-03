namespace CineRate.Domain.Entities
{
    public class MovieReview : BaseEntity
    {
        #region Properties

        public int MovieId { get; set; }

        public int UserId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        #endregion

        #region Navigation Properties

        public Movie Movie { get; set; } = null!;

        public ApplicationUser User { get; set; } = null!;

        #endregion
    }
}