namespace CineRate.Application.Common.DTOs.MovieReviews
{
    public class CreateMovieReviewDto
    {
        #region Properties

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        #endregion
    }
}