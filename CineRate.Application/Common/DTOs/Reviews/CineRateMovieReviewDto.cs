namespace CineRate.Application.Common.DTOs.Reviews
{
    public class CineRateMovieReviewDto
    {
        #region Properties

        public int Id { get; set; }

        public int UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }

        #endregion
    }
}