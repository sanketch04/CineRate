
using CineRate.Application.Common.Interfaces;
using MediatR;

namespace CineRate.Application.Movies.Commands.UpdateMovie
{
    public class UpdateMovieCommandHandler
        : IRequestHandler<UpdateMovieCommand, bool>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;
        private readonly IPosterStorageService _posterStorageService;

        #endregion

        #region Ctor

        public UpdateMovieCommandHandler(
            IMovieRepository movieRepository,
            IPosterStorageService posterStorageService)
        {
            _movieRepository = movieRepository;
            _posterStorageService = posterStorageService;
        }

        #endregion

        #region Handle

        public async Task<bool> Handle(
            UpdateMovieCommand command,
            CancellationToken cancellationToken)
        {
            var existingMovie =
                await _movieRepository.GetByIdAsync(
                    command.Id,
                    cancellationToken);

            if (existingMovie == null)
            {
                return false;
            }

            var oldPosterUrl = existingMovie.PosterUrl;
            string? newPosterUrl = null;

            // Step 1: Save new poster if one was uploaded.
            if (command.PosterStream != null
                && !string.IsNullOrWhiteSpace(command.PosterExtension))
            {
                newPosterUrl =
                    await _posterStorageService.SavePosterAsync(
                        command.PosterStream,
                        command.PosterExtension,
                        cancellationToken);
            }

            try
            {
                // Step 2: Update movie details.
                existingMovie.Title = command.Title;
                existingMovie.DirectorName = command.DirectorName;
                existingMovie.ReleaseYear = command.ReleaseYear;
                existingMovie.Genre = command.Genre;
                existingMovie.Description = command.Description;

                if (!string.IsNullOrWhiteSpace(newPosterUrl))
                {
                    existingMovie.PosterUrl = newPosterUrl;
                }

                existingMovie.UpdatedAtUtc = DateTime.UtcNow;

                await _movieRepository.UpdateAsync(
                    existingMovie,
                    cancellationToken);
            }
            catch
            {
                // Step 3: Remove new poster if database update fails.
                if (!string.IsNullOrWhiteSpace(newPosterUrl))
                {
                    await _posterStorageService.DeletePosterAsync(
                        newPosterUrl,
                        CancellationToken.None);
                }

                throw;
            }

            // Step 4: Delete old poster only after DB update succeeds.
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
    }
}
