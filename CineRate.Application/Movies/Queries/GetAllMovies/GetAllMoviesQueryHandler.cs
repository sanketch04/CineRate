
using CineRate.Application.Common.DTOs;
using CineRate.Application.Common.Interfaces;
using MediatR;

namespace CineRate.Application.Movies.Queries.GetAllMovies
{
    public class GetAllMoviesQueryHandler : IRequestHandler<GetAllMoviesQuery, List<MovieResponseDto>>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;
        private readonly ICacheService _cacheService;

        #endregion

        #region Ctor

        public GetAllMoviesQueryHandler(
            IMovieRepository movieRepository, ICacheService cacheService)
        {
            _movieRepository = movieRepository;
            _cacheService = cacheService;
        }

        #endregion

        #region Handle

        public async Task<List<MovieResponseDto>> Handle(GetAllMoviesQuery request,CancellationToken cancellationToken)
        {

            #region Cache Key

            var cacheKey = "movies:all";

            #endregion

            #region Check Cache
            var cachedMovies = await _cacheService
                               .GetAsync<List<MovieResponseDto>>(cacheKey,cancellationToken);
                                 if (cachedMovies != null)
                                 {
                                   return cachedMovies;
                                 }
            #endregion

            #region Get Movies From Database

            var movies = await _movieRepository.GetAllAsync(cancellationToken);

            #endregion

            #region Map Response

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

            #endregion

            #region Save To Cache

            await _cacheService.SetAsync(cacheKey,response,TimeSpan.FromMinutes(5),cancellationToken);

            #endregion

            return response;

        }

        #endregion
    }
}
