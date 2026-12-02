
using System.Linq;

using CineRate.Application.Common.DTOs.Tmdb;
using CineRate.Application.Common.Interfaces;

using MediatR;

namespace CineRate.Application.Movies.Queries.GetTmdbMovieDetails
{
    public class GetTmdbMovieDetailsQueryHandler : IRequestHandler<GetTmdbMovieDetailsQuery,TmdbMovieDetailsResponseDto?>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;
        private readonly ITmdbMovieService _tmdbMovieService;
        private readonly ICacheService _cacheService;

        #endregion

        #region Ctor

        public GetTmdbMovieDetailsQueryHandler(
            IMovieRepository movieRepository,
            ITmdbMovieService tmdbMovieService,
            ICacheService cacheService)
        {
            _movieRepository = movieRepository;
            _tmdbMovieService = tmdbMovieService;
            _cacheService = cacheService;
        }

        #endregion

        #region Handle

        public async Task<TmdbMovieDetailsResponseDto?> Handle(GetTmdbMovieDetailsQuery query,
            CancellationToken cancellationToken)
        {
            #region Cache Key

            var cacheKey = $"tmdb:movie:{query.CineRateMovieId}:reviews:page:{query.ReviewPage}";

            #endregion

            #region Check Cache

            var cachedResponse = await _cacheService
                .GetAsync<TmdbMovieDetailsResponseDto>(
                    cacheKey,
                    cancellationToken);

            if (cachedResponse != null)
            {
                return cachedResponse;
            }

            #endregion

            var movie = await _movieRepository.GetByIdAsync(query.CineRateMovieId,cancellationToken);

            if (movie == null)
            {
                return null;
            }

            if (!movie.TmdbMovieId.HasValue|| movie.TmdbMovieId.Value <= 0)
            {
                throw new InvalidOperationException( $"Movie '{movie.Title}' does not have a TMDB ID.");
            }

            int tmdbMovieId = movie.TmdbMovieId.Value;

            var tmdbDetails =
                await _tmdbMovieService.GetMovieDetailsAsync(
                    tmdbMovieId,
                    cancellationToken);

            var tmdbReviews = await _tmdbMovieService.GetMovieReviewsAsync(
                            tmdbMovieId,
                            query.ReviewPage,
                            cancellationToken);

            var response = new TmdbMovieDetailsResponseDto
            {
                CineRateMovieId = movie.Id,
                TmdbMovieId = tmdbDetails.Id,
                Title = tmdbDetails.Title,
                Overview = tmdbDetails.Overview,
                ReleaseDate = tmdbDetails.ReleaseDate,
                Runtime = tmdbDetails.Runtime,
                PosterPath = tmdbDetails.PosterPath,
                BackdropPath = tmdbDetails.BackdropPath,
                VoteAverage = tmdbDetails.VoteAverage,
                VoteCount = tmdbDetails.VoteCount,
                Popularity = tmdbDetails.Popularity,

                Genres = tmdbDetails.Genres
                    .Select(genre => genre.Name)
                    .ToList(),

                Reviews = tmdbReviews.Results,

                ReviewPage = tmdbReviews.Page,
                TotalReviewPages = tmdbReviews.TotalPages,
                TotalReviews = tmdbReviews.TotalResults
            };

            #region Save To Cache

            await _cacheService.SetAsync(
                cacheKey,
                response,
                TimeSpan.FromMinutes(15),
                cancellationToken);

            #endregion

            return response;
        }

        #endregion
    }
}
