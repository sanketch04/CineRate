
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;

using MediatR;

namespace CineRate.Application.Movies.Commands.CreateMovie
{
    public class CreateMovieCommandHandler
        : IRequestHandler<CreateMovieCommand, int>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;
        private readonly ITmdbMovieService _tmdbMovieService;

        #endregion

        #region Ctor

        public CreateMovieCommandHandler(
            ITmdbMovieService tmdbMovieService,
            IMovieRepository movieRepository)
        {
            _tmdbMovieService = tmdbMovieService;
            _movieRepository = movieRepository;
        }

        #endregion

        #region Handle

        public async Task<int> Handle(
            CreateMovieCommand command,
            CancellationToken cancellationToken)
        {
            // Step 1: Search TMDB by title and release year.
            var tmdbMovies =
                await _tmdbMovieService.SearchMoviesAsync(
                    command.Title,
                    command.ReleaseYear,
                    cancellationToken);

            // Step 2: Try exact title and year matching.
            var matchedMovie = tmdbMovies.FirstOrDefault(movie =>
                IsSameTitle(movie.Title, command.Title)
                &&
                GetReleaseYear(movie.ReleaseDate)
                    == command.ReleaseYear);

            // Step 3: Try original title if available.
            if (matchedMovie == null)
            {
                matchedMovie = tmdbMovies.FirstOrDefault(movie =>
                    IsSameTitle(movie.OriginalTitle, command.Title)
                    &&
                    GetReleaseYear(movie.ReleaseDate)
                        == command.ReleaseYear);
            }

            // Step 4: Fallback to a unique movie from that year.
            if (matchedMovie == null)
            {
                var yearMatches = tmdbMovies
                    .Where(movie =>
                        GetReleaseYear(movie.ReleaseDate)
                            == command.ReleaseYear)
                    .ToList();

                if (yearMatches.Count == 1)
                {
                    matchedMovie = yearMatches[0];
                }
            }

            // Step 5: Do not create a movie without a TMDB match.
            if (matchedMovie == null)
            {
                throw new InvalidOperationException(
                    $"TMDB movie match not found for " +
                    $"'{command.Title}' ({command.ReleaseYear}). " +
                    "Please check the movie title and release year.");
            }

            int tmdbMovieId = matchedMovie.Id;

            // Step 6: Create CineRate movie.
            var movie = new Movie
            {
                Title = command.Title,
                DirectorName = command.DirectorName,
                ReleaseYear = command.ReleaseYear,
                Genre = command.Genre,
                Description = command.Description,
                PosterUrl = command.PosterUrl,
                TmdbMovieId = tmdbMovieId,
                CreatedAtUtc = DateTime.UtcNow
            };

            var createdMovie =
                await _movieRepository.AddAsync(
                    movie,
                    cancellationToken);

            return createdMovie.Id;
        }

        #endregion

        #region TMDB Matching Helpers

        private static bool IsSameTitle(
            string? tmdbTitle,
            string cineRateTitle)
        {
            if (string.IsNullOrWhiteSpace(tmdbTitle)
                || string.IsNullOrWhiteSpace(cineRateTitle))
            {
                return false;
            }

            return string.Equals(
                tmdbTitle.Trim(),
                cineRateTitle.Trim(),
                StringComparison.OrdinalIgnoreCase);
        }

        private static int? GetReleaseYear(string? releaseDate)
        {
            if (string.IsNullOrWhiteSpace(releaseDate)
                || releaseDate.Length < 4)
            {
                return null;
            }

            if (int.TryParse(
                releaseDate.Substring(0, 4),
                out int year))
            {
                return year;
            }

            return null;
        }

        #endregion
    }
}
