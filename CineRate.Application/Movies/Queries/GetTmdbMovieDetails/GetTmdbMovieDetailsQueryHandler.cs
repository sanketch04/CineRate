
using System.Linq;

using CineRate.Application.Common.DTOs.Tmdb;
using CineRate.Application.Common.Interfaces;

using MediatR;

namespace CineRate.Application.Movies.Queries.GetTmdbMovieDetails
{
    public class GetTmdbMovieDetailsQueryHandler
        : IRequestHandler<
            GetTmdbMovieDetailsQuery,
            TmdbMovieDetailsResponseDto?>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;
        private readonly ITmdbMovieService _tmdbMovieService;

        #endregion

        #region Ctor

        public GetTmdbMovieDetailsQueryHandler(
            IMovieRepository movieRepository,
            ITmdbMovieService tmdbMovieService)
        {
            _movieRepository = movieRepository;
            _tmdbMovieService = tmdbMovieService;
        }

        #endregion

        #region Handle

        public async Task<TmdbMovieDetailsResponseDto?> Handle(
            GetTmdbMovieDetailsQuery query,
            CancellationToken cancellationToken)
        {
            // Step 1: Get CineRate movie from database.
            var movie = await _movieRepository.GetByIdAsync(
                query.CineRateMovieId,
                cancellationToken);

            if (movie == null)
            {
                return null;
            }

            // Step 2: Check stored TMDB ID.
            if (!movie.TmdbMovieId.HasValue
                || movie.TmdbMovieId.Value <= 0)
            {
                throw new InvalidOperationException(
                    $"Movie '{movie.Title}' does not have a TMDB ID.");
            }

            int tmdbMovieId = movie.TmdbMovieId.Value;

            // Step 3: Get TMDB movie details.
            var tmdbDetails =
                await _tmdbMovieService.GetMovieDetailsAsync(
                    tmdbMovieId,
                    cancellationToken);

            // Step 4: Get TMDB reviews.
            var tmdbReviews =
                await _tmdbMovieService.GetMovieReviewsAsync(
                    tmdbMovieId,
                    query.ReviewPage,
                    cancellationToken);

            // Step 5: Map TMDB data to CineRate response.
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

            return response;
        }

        #endregion
    }
}
