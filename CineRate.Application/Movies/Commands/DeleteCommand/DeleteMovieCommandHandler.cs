
using CineRate.Application.Common.Interfaces;
using MediatR;

namespace CineRate.Application.Movies.Commands.DeleteMovie
{
    public class DeleteMovieCommandHandler : IRequestHandler<DeleteCommand, int>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;
        private readonly IPosterStorageService _posterStorageService;

        #endregion

        #region Ctor

        public DeleteMovieCommandHandler(
            IMovieRepository movieRepository,
            IPosterStorageService posterStorageService)
        {
            _movieRepository = movieRepository;
            _posterStorageService = posterStorageService;
        }

        #endregion

        #region Handle

        public async Task<int> Handle(
            DeleteCommand command,
            CancellationToken cancellationToken)
        {
            var movie = await _movieRepository.GetByIdAsync(
                command.Id,
                cancellationToken);

            if (movie == null)
            {
                return 0;
            }

            // Delete database record first.
            await _movieRepository.DeleteAsync(
                movie,
                cancellationToken);

            // Delete poster after successful database deletion.
            if (!string.IsNullOrWhiteSpace(movie.PosterUrl))
            {
                await _posterStorageService.DeletePosterAsync(
                    movie.PosterUrl,
                    cancellationToken);
            }

            return movie.Id;
        }

        #endregion
    }
}
