
using CineRate.Application.Common.Interfaces;
using MediatR;

namespace CineRate.Application.Movies.Commands.UpdateMovie
{
    public class UpdateMovieCommandHandler : IRequestHandler<UpdateMovieCommand, bool>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;
        private readonly IPosterStorageService _posterStorageService;
        private readonly ICacheService _cacheService;

        #endregion

        #region Ctor

        public UpdateMovieCommandHandler(
            IMovieRepository movieRepository,
            IPosterStorageService posterStorageService,
            ICacheService cacheService)
        {
            _movieRepository = movieRepository;
            _posterStorageService = posterStorageService;
            _cacheService = cacheService;
        }

        #endregion

        #region Handle

        public async Task<bool> Handle(UpdateMovieCommand command,CancellationToken cancellationToken)
        {
            var existingMovie =await _movieRepository.GetByIdAsync(
                                command.Id,
                                cancellationToken);

            if (existingMovie == null)
            {
                return false;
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
    }
}
