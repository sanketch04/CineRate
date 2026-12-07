namespace CineRate.Application.Common.DTOs.MovieReviews
{
    public class MovieReviewResponseDto
    {
        #region Properties

        public int Id { get; set; }

        public int MovieId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? UpdatedAtUtc { get; set; }

        #endregion

        #region User

        public ReviewUserDto User { get; set; } = new();

        #endregion
    }
}