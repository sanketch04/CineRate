
namespace CineRate.Application.Common.DTOs
{
    public class MovieResponseDto
    {
        #region Properties

        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string DirectorName { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }

        public string Genre { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? UpdatedAtUtc { get; set; }

        public string? PosterUrl { get; set; }

        #region TMDB Properties

        public int? TmdbMovieId { get; set; }

        #endregion

        #endregion
    }
}
