
namespace CineRate.Domain.Entities
{
    public class Movie : BaseEntity
    {
        #region Properties

        public string Title { get; set; } = string.Empty;

        public string DirectorName { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }

        public string Genre { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? PosterUrl { get; set; }

        public int? TmdbMovieId { get; set; }

        #region Navigation Properties

        public ICollection<MovieReview> Reviews { get; set; }= new List<MovieReview>();

        #endregion


        #endregion
    }
}
