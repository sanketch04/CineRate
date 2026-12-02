
using CineRate.Application.Common.DTOs;
using CineRate.Application.Common.Interfaces;
using CineRate.Application.Movies.Queries.GetById;
using MediatR;

namespace CineRate.Application.Movies.Queries.GetMovieById
{
    public class GetMovieByIdQueryHandler: IRequestHandler<GetMovieByIdQuery, MovieResponseDto?>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;

        #endregion

        #region Ctor

        public GetMovieByIdQueryHandler(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        #endregion

        #region Handle

        public async Task<MovieResponseDto?> Handle(GetMovieByIdQuery query,
            CancellationToken cancellationToken)
        {

            var movie = await _movieRepository.GetByIdAsync(query.Id, cancellationToken);

            if (movie == null)
            {
                return null;
            }

            var response = new MovieResponseDto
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
            };

            return response;
        }

        #endregion
    }
}
