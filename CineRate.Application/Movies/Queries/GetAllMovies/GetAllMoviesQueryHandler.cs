
using CineRate.Application.Common.DTOs;
using CineRate.Application.Common.Interfaces;
using MediatR;

namespace CineRate.Application.Movies.Queries.GetAllMovies
{
    public class GetAllMoviesQueryHandler: IRequestHandler<GetAllMoviesQuery, List<MovieResponseDto>>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;

        #endregion

        #region Ctor

        public GetAllMoviesQueryHandler(
            IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        #endregion

        #region Handle

        public async Task<List<MovieResponseDto>> Handle(GetAllMoviesQuery request,CancellationToken cancellationToken)
        {
            var movies = await _movieRepository.GetAllAsync(cancellationToken);


            var response = movies.Select(movie => new MovieResponseDto
            {
                Id = movie.Id,
                Title = movie.Title,
                DirectorName = movie.DirectorName,
                ReleaseYear = movie.ReleaseYear,
                Genre = movie.Genre,
                Description = movie.Description,
                CreatedAtUtc = movie.CreatedAtUtc,
                UpdatedAtUtc = movie.UpdatedAtUtc,
                PosterUrl = movie.PosterUrl,
                TmdbMovieId = movie.TmdbMovieId
            }).ToList();

            return response;

        }

        #endregion
    }
}
