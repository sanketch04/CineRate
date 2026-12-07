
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
        private readonly ICacheService _cacheService;

        #endregion

        #region Ctor

        public GetMovieByIdQueryHandler(IMovieRepository movieRepository,
             ICacheService cacheService)
        {
            _movieRepository = movieRepository;
            _cacheService = cacheService;
        }

        #endregion

        #region Handle

        public async Task<MovieResponseDto?> Handle( GetMovieByIdQuery request,CancellationToken cancellationToken)
        {
            #region Cache Key

            var cacheKey = $"movie:{request.Id}";

            #endregion

            #region Check Cache

            var cachedMovie = await _cacheService
                              .GetAsync<MovieResponseDto>(
                                   cacheKey,
                                   cancellationToken);

            if (cachedMovie != null)
            {
                return cachedMovie;
            }

            #endregion

            #region Get Movie From Database

            var movie = await _movieRepository.GetByIdAsync(
                request.Id,
                cancellationToken);

            if (movie == null)
            {
                return null;
            }

            #endregion

            #region Map Response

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

            #endregion

            #region Save To Cache

            await _cacheService.SetAsync(
                cacheKey,
                response,
                TimeSpan.FromMinutes(10),
                cancellationToken);

            #endregion

            return response;
        }

        #endregion

    }
}
