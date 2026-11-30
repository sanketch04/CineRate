using CineRate.Application.Common.Interfaces;
using CineRate.Application.Movies.Commands.DeleteMovie;
using CineRate.Domain.Entities;
using MediatR;

namespace CineRate.Application.Movies.Commands.CreateMovie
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
        public async Task<int> Handle(DeleteCommand command,CancellationToken cancellationToken)
        {
            
            var movie = await _movieRepository.GetByIdAsync(command.Id, cancellationToken);
            if (movie == null)
            {
                throw new KeyNotFoundException($"Movie with ID {command.Id} was not found.");
            }

            if (!string.IsNullOrWhiteSpace(movie.PosterUrl))
            {
                await _posterStorageService.DeletePosterAsync(movie.PosterUrl,cancellationToken);
            }

            await _movieRepository.DeleteAsync(movie,cancellationToken);

            return movie.Id;
        }



        #endregion
    }
}
