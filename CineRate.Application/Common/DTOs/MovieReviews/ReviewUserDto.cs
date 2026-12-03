namespace CineRate.Application.Common.DTOs.MovieReviews
{
    public class ReviewUserDto
    {
        #region Properties

        public int Id { get; set; }

        public string DisplayName { get; set; } = string.Empty;

        public string? ProfileImageUrl { get; set; }

        #endregion
    }
}