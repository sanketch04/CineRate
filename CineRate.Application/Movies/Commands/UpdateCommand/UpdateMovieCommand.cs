
using MediatR;
using System.IO;

namespace CineRate.Application.Movies.Commands.UpdateMovie
{
    public class UpdateMovieCommand : IRequest<bool>
    {
        #region Properties

        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string DirectorName { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }

        public string Genre { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public Stream? PosterStream { get; set; }

        public string? PosterExtension { get; set; }

        #endregion
    }
}
