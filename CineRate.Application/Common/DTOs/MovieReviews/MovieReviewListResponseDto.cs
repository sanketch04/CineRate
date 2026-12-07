namespace CineRate.Application.Common.DTOs.MovieReviews
{
    public class MovieReviewListResponseDto
    {
        #region Properties

        public int MovieId { get; set; }

        public double AverageRating { get; set; }

        public int TotalReviews { get; set; }

        public int Page { get; set; }

        public int PageSize { get; set; }

        public List<MovieReviewResponseDto> Reviews { get; set; }
            = new List<MovieReviewResponseDto>();

        #endregion
    }
}