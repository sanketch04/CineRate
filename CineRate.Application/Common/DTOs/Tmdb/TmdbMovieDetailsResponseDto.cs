
namespace CineRate.Application.Common.DTOs.Tmdb
{
    public class TmdbMovieDetailsResponseDto
    {
        #region Properties

        public int CineRateMovieId { get; set; }

        public int TmdbMovieId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Overview { get; set; }

        public string? ReleaseDate { get; set; }

        public int? Runtime { get; set; }

        public string? PosterPath { get; set; }

        public string? BackdropPath { get; set; }

        public double VoteAverage { get; set; }

        public int VoteCount { get; set; }

        public double Popularity { get; set; }

        public List<string> Genres { get; set; }
            = new List<string>();

        public List<TmdbMovieReviewDto> Reviews { get; set; }
            = new List<TmdbMovieReviewDto>();

        public int ReviewPage { get; set; }

        public int TotalReviewPages { get; set; }

        public int TotalReviews { get; set; }

        #endregion
    }
}
