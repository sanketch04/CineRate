using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CineRate.Application.Common.DTOs.Reviews;
using CineRate.Application.Common.DTOs.Tmdb;
using CineRate.Application.Common.Interfaces;
using MediatR;

namespace CineRate.Application.Movies.Queries.GetTmdbMovieDetails
{
    public class GetTmdbMovieDetailsQueryHandler : IRequestHandler<GetTmdbMovieDetailsQuery, TmdbMovieDetailsResponseDto?>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;
        private readonly IMovieReviewRepository _movieReviewRepository;
        private readonly ITmdbMovieService _tmdbMovieService;
        private readonly ICacheService _cacheService;

        #endregion

        #region Ctor

        public GetTmdbMovieDetailsQueryHandler(
            IMovieRepository movieRepository,
            IMovieReviewRepository movieReviewRepository,
            ITmdbMovieService tmdbMovieService,
            ICacheService cacheService)
        {
            _movieRepository = movieRepository;
            _movieReviewRepository = movieReviewRepository;
            _tmdbMovieService = tmdbMovieService;
            _cacheService = cacheService;
        }

        #endregion

        #region Handle

        public async Task<TmdbMovieDetailsResponseDto?> Handle(GetTmdbMovieDetailsQuery query,
            CancellationToken cancellationToken)
        {
            #region Cache Version

            var versionKey = $"reviews:movie:{query.CineRateMovieId}:version";

            var cacheVersion = await _cacheService.GetAsync<int>(
                versionKey,
                cancellationToken);

            #endregion

            #region Cache Key

            var cacheKey = $"tmdb:movie:{query.CineRateMovieId}:reviews:page:{query.ReviewPage}:v{cacheVersion}";

            #endregion

            #region Check Cache

            var cachedResponse = await _cacheService
                .GetAsync<TmdbMovieDetailsResponseDto>(
                    cacheKey,
                    cancellationToken);

            if (cachedResponse != null)
                return cachedResponse;

            #endregion

            #region Get CineRate Movie

            var movie = await _movieRepository.GetByIdAsync(
                query.CineRateMovieId,
                cancellationToken);

            if (movie == null)
                return null;

            if (!movie.TmdbMovieId.HasValue ||
                movie.TmdbMovieId.Value <= 0)
            {
                throw new InvalidOperationException(
                    $"Movie '{movie.Title}' does not have a TMDB ID.");
            }

            int tmdbMovieId = movie.TmdbMovieId.Value;

            #endregion

            #region Get TMDB Details And Reviews

            var tmdbDetails = await _tmdbMovieService.GetMovieDetailsAsync(
                tmdbMovieId,
                cancellationToken);

            var tmdbReviews = await _tmdbMovieService.GetMovieReviewsAsync(
                tmdbMovieId,
                query.ReviewPage,
                cancellationToken);

            #endregion

            #region Get CineRate Reviews

            const int pageSize = 10;

            var cineRateReviews = await _movieReviewRepository.GetByMovieIdAsync(
                movie.Id,
                query.ReviewPage,
                pageSize,
                cancellationToken);

            var cineRateReviewCount =
                await _movieReviewRepository.GetReviewCountAsync(
                    movie.Id,
                    cancellationToken);

            var cineRateAverageRating =
                await _movieReviewRepository.GetAverageRatingAsync(
                    movie.Id,
                    cancellationToken);

            #endregion

            #region Create Response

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

                // TMDB 
                Reviews = tmdbReviews.Results,
                ReviewPage = tmdbReviews.Page,
                TotalReviewPages = tmdbReviews.TotalPages,
                TotalReviews = tmdbReviews.TotalResults,

                // CineRate 
                CineRateReviews = cineRateReviews
                    .Select(review => new CineRateMovieReviewDto
                    {
                        Id = review.Id,
                        UserId = review.UserId,
                        UserName = review.User.UserName ?? string.Empty,
                        Rating = review.Rating,
                        Comment = review.Comment,
                        CreatedAtUtc = review.CreatedAtUtc
                    })
                    .ToList(),

                CineRateReviewCount = cineRateReviewCount,
                CineRateAverageRating = cineRateAverageRating
            };

            #endregion

            #region Set Cache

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