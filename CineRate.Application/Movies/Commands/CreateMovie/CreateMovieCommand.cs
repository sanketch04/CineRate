
using MediatR;

namespace CineRate.Application.Movies.Commands.CreateMovie
{
    public class CreateMovieCommand:IRequest<int>
    {
        #region Properties

        public string Title { get; set; } = string.Empty;

        public string DirectorName { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }

        public string Genre { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? PosterUrl { get; set; }

        //TMDB URL--Live 
        public int? TmdbMovieId { get; set; }

        #endregion
    }
}
