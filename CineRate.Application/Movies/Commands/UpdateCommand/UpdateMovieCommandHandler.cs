using CineRate.Application.Common.Interfaces;
using CineRate.Application.Movies.Commands.DeleteMovie;
using CineRate.Domain.Entities;
using MediatR;

namespace CineRate.Application.Movies.Commands.UpdateMovie
{
    public class UpdateMovieCommandHandler : IRequestHandler<UpdateMovieCommand, bool>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;

        #endregion

        #region Ctor

        public UpdateMovieCommandHandler(
            IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

       

        #endregion

        #region HandleAsync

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

            existingMovie.Title = command.Title;
            existingMovie.DirectorName = command.DirectorName;
            existingMovie.ReleaseYear = command.ReleaseYear;
            existingMovie.Genre = command.Genre;
            existingMovie.Description = command.Description;

            if (!string.IsNullOrWhiteSpace(command.PosterUrl))
            {
                existingMovie.PosterUrl = command.PosterUrl;
            }

            existingMovie.UpdatedAtUtc = DateTime.UtcNow;

            await _movieRepository.UpdateAsync(
                existingMovie,
                cancellationToken);

            return true;
        }

        

        #endregion
    }
}