
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using CineRate.Application.Common.Interfaces;

using MediatR;

namespace CineRate.Application.Movies.Commands.UpdateMovie
{
    public class UpdateMovieCommandHandler : IRequestHandler<UpdateMovieCommand, bool>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;
        private readonly ITmdbMovieService _tmdbMovieService;
        private readonly IPosterStorageService _posterStorageService;
        private readonly ICacheService _cacheService;

        #endregion

        #region Ctor

        public UpdateMovieCommandHandler(
            IMovieRepository movieRepository,
            ITmdbMovieService tmdbMovieService,
            IPosterStorageService posterStorageService,
            ICacheService cacheService)
        {
            _movieRepository = movieRepository;
            _tmdbMovieService = tmdbMovieService;
            _posterStorageService = posterStorageService;
            _cacheService = cacheService;
        }

        #endregion

        #region Handle

        public async Task<bool> Handle(
            UpdateMovieCommand command,
            CancellationToken cancellationToken)
        {
            var existingMovie = await _movieRepository.GetByIdAsync(
                                command.Id,
                                cancellationToken);

            if (existingMovie == null)
            {
                return false;
            }

            var tmdbMovies = await _tmdbMovieService.SearchMoviesAsync(
                                command.Title,
                                command.ReleaseYear,
                                cancellationToken);

            var matchedMovie = tmdbMovies.FirstOrDefault(movie =>
                IsSameTitle(movie.Title, command.Title)
                &&
                GetReleaseYear(movie.ReleaseDate) == command.ReleaseYear);

            if (matchedMovie == null)
            {
                matchedMovie = tmdbMovies.FirstOrDefault(movie =>
                    IsSameTitle(movie.OriginalTitle, command.Title)
                    &&
                    GetReleaseYear(movie.ReleaseDate) == command.ReleaseYear);
            }

            if (matchedMovie == null)
            {
                var yearMatches = tmdbMovies
                    .Where(movie =>
                        GetReleaseYear(movie.ReleaseDate) == command.ReleaseYear)
                    .ToList();

                if (yearMatches.Count == 1)
                {
                    matchedMovie = yearMatches[0];
                }
            }

            if (matchedMovie == null)
            {
                throw new InvalidOperationException(
                    $"TMDB movie match not found for '{command.Title}' ({command.ReleaseYear}).");
            }

            var oldPosterUrl = existingMovie.PosterUrl;
            string? newPosterUrl = null;

            if (command.PosterStream != null
                && !string.IsNullOrWhiteSpace(command.PosterExtension))
            {
                newPosterUrl = await _posterStorageService.SavePosterAsync(
                                    command.PosterStream,
                                    command.PosterExtension,
                                    cancellationToken);
            }

            try
            {
                existingMovie.Title = command.Title;
                existingMovie.DirectorName = command.DirectorName;
                existingMovie.ReleaseYear = command.ReleaseYear;
                existingMovie.Genre = command.Genre;
                existingMovie.Description = command.Description;
                existingMovie.TmdbMovieId = matchedMovie.Id;

                if (!string.IsNullOrWhiteSpace(newPosterUrl))
                {
                    existingMovie.PosterUrl = newPosterUrl;
                }

                existingMovie.UpdatedAtUtc = DateTime.UtcNow;

                await _movieRepository.UpdateAsync(
                    existingMovie,
                    cancellationToken);

                await _cacheService.RemoveAsync(
                    $"movie:{command.Id}",
                    cancellationToken);

                await _cacheService.RemoveAsync(
                    "movies:all",
                    cancellationToken);
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(newPosterUrl))
                {
                    await _posterStorageService.DeletePosterAsync(
                        newPosterUrl,
                        CancellationToken.None);
                }

                throw;
            }

            if (!string.IsNullOrWhiteSpace(newPosterUrl)
                && !string.IsNullOrWhiteSpace(oldPosterUrl))
            {
                await _posterStorageService.DeletePosterAsync(
                    oldPosterUrl,
                    cancellationToken);
            }

            return true;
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
