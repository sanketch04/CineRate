
using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;
using MediatR;

namespace CineRate.Application.Movies.Commands.CreateMovie
{
    public class CreateMovieCommandHandler:IRequestHandler<CreateMovieCommand,int>
    {
        #region Fields

        private readonly IMovieRepository _movieRepository;

        #endregion

        #region Ctor

        public CreateMovieCommandHandler(
            IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        #endregion

        #region Handle

        public async Task<int> Handle(
            CreateMovieCommand command,
            CancellationToken cancellationToken)
        {
            var movie = new Movie
            {
                Title = command.Title,
                DirectorName = command.DirectorName,
                ReleaseYear = command.ReleaseYear,
                Genre = command.Genre,
                Description = command.Description,
                PosterUrl = command.PosterUrl
            };

            var createdMovie = await _movieRepository.AddAsync(
                movie,
                cancellationToken);

            return createdMovie.Id;
        }

        #endregion
    }
}
