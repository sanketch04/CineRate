using Microsoft.AspNetCore.Http;

namespace CineRate.Application.Common.DTOs
{
    public class CreateMovieDto
    {
        #region Properties

        public string Title { get; set; } = string.Empty;

        public string DirectorName { get; set; } = string.Empty;

        public int ReleaseYear { get; set; }

        public string Genre { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public IFormFile? Poster { get; set; }

        #endregion
    }
}