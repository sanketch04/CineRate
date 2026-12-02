
using System;
using System.Linq;
using System.IO;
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
        private readonly IPosterStorageService _posterStorageService;

        #endregion

        #region Ctor

        public CreateMovieCommandHandler(
            ITmdbMovieService tmdbMovieService,
            IMovieRepository movieRepository,
            IPosterStorageService posterStorageService)
        {
            _tmdbMovieService = tmdbMovieService;
            _movieRepository = movieRepository;
            _posterStorageService = posterStorageService;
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

            // Step 2: Match exact title and year.
            var matchedMovie = tmdbMovies.FirstOrDefault(movie =>
                IsSameTitle(movie.Title, command.Title)
                &&
                GetReleaseYear(movie.ReleaseDate)
                    == command.ReleaseYear);

            // Step 3: Try original title.
            if (matchedMovie == null)
            {
                matchedMovie = tmdbMovies.FirstOrDefault(movie =>
                    IsSameTitle(movie.OriginalTitle, command.Title)
                    &&
                    GetReleaseYear(movie.ReleaseDate)
                        == command.ReleaseYear);
            }

            // Step 4: Use unique year match as fallback.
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

            // Step 5: Require a TMDB match.
            if (matchedMovie == null)
            {
                throw new InvalidOperationException(
                    $"TMDB movie match not found for " +
                    $"'{command.Title}' ({command.ReleaseYear}).");
            }

            // Step 6: Save poster through the service.
            string? posterUrl = null;

            if (command.PosterStream != null
                && !string.IsNullOrWhiteSpace(command.PosterExtension))
            {
                posterUrl =
                    await _posterStorageService.SavePosterAsync(
                        command.PosterStream,
                        command.PosterExtension,
                        cancellationToken);
            }

            try
            {
                // Step 7: Create CineRate movie.
                var movie = new Movie
                {
                    Title = command.Title,
                    DirectorName = command.DirectorName,
                    ReleaseYear = command.ReleaseYear,
                    Genre = command.Genre,
                    Description = command.Description,
                    PosterUrl = posterUrl,
                    TmdbMovieId = matchedMovie.Id,
                    CreatedAtUtc = DateTime.UtcNow
                };

                var createdMovie =
                    await _movieRepository.AddAsync(
                        movie,
                        cancellationToken);

                return createdMovie.Id;
            }
            catch
            {
                // Step 8: Clean up poster if database save fails.
                if (!string.IsNullOrWhiteSpace(posterUrl))
                {
                    await _posterStorageService.DeletePosterAsync(
                        posterUrl,
                        CancellationToken.None);
                }

                throw;
            }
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
