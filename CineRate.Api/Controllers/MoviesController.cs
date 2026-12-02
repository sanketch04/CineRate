using CineRate.Application.Common.DTOs;
using CineRate.Application.Common.Interfaces;
using CineRate.Application.Movies.Commands.CreateMovie;
using CineRate.Application.Movies.Commands.DeleteMovie;
using CineRate.Application.Movies.Commands.UpdateMovie;
using CineRate.Application.Movies.Queries.GetAllMovies;
using CineRate.Application.Movies.Queries.GetById;
using CineRate.Application.Movies.Queries.GetMovieById;
using CineRate.Application.Movies.Queries.GetTmdbMovieDetails;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Linq;

namespace CineRate.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        #region Fields

        private readonly ISender _sender;

        #endregion

        #region Ctor

        public MoviesController(
            ISender sender)
        {
            _sender = sender;
        }

        #endregion


        #region Create Movie

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateMovie(
            [FromForm] CreateMovieDto dto,
            CancellationToken cancellationToken)
        {
            var allowedExtensions = new[]
            {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

            Stream? posterStream = null;
            string? posterExtension = null;

            if (dto.Poster != null && dto.Poster.Length > 0)
            {
                posterExtension = Path.GetExtension(
                    dto.Poster.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(posterExtension))
                {
                    return BadRequest(new
                    {
                        message = "Only JPG, JPEG, PNG, and WEBP poster images are allowed."
                    });
                }

                posterStream = dto.Poster.OpenReadStream();
            }

            try
            {
                var command = new CreateMovieCommand
                {
                    Title = dto.Title,
                    DirectorName = dto.DirectorName,
                    ReleaseYear = dto.ReleaseYear,
                    Genre = dto.Genre,
                    Description = dto.Description,
                    PosterStream = posterStream,
                    PosterExtension = posterExtension
                };

                var movieId = await _sender.Send(
                    command,
                    cancellationToken);

                return Created(
                    $"/api/movies/{movieId}",
                    new
                    {
                        id = movieId,
                        message = "Movie created successfully."
                    });
            }
            finally
            {
                if (posterStream != null)
                {
                    await posterStream.DisposeAsync();
                }
            }
        }

        #endregion


        #region Get Movie By Id

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMovieById(int id,CancellationToken cancellationToken)
        {
            var query = new GetMovieByIdQuery(id);

            var movie = await _sender.Send(query,cancellationToken);

            if (movie == null)
            {
                return NotFound(new
                {
                    message = $"Movie with ID {id} was not found."
                });
            }

            return Ok(movie);
        }

        #endregion

        #region Get All Movies

        [HttpGet]
        public async Task<IActionResult> GetAllMovies(CancellationToken cancellationToken)
        {
            var query = new GetAllMoviesQuery();

            var movies = await _sender.Send(query,cancellationToken);

            if (movies == null || movies.Count == 0)
            {
                return Ok(new
                {
                    message = "No movies found.",
                    data = movies
                });
            }

            return Ok(movies);
        }

        #endregion


        #region Update Movie

        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateMovie(
            int id,
            [FromForm] CreateMovieDto dto,
            CancellationToken cancellationToken)
        {
            var allowedExtensions = new[]
            {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

            Stream? posterStream = null;
            string? posterExtension = null;

            if (dto.Poster != null && dto.Poster.Length > 0)
            {
                posterExtension = Path.GetExtension(
                    dto.Poster.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(posterExtension))
                {
                    return BadRequest(new
                    {
                        message = "Only JPG, JPEG, PNG, and WEBP posters are allowed."
                    });
                }

                posterStream = dto.Poster.OpenReadStream();
            }

            try
            {
                var command = new UpdateMovieCommand
                {
                    Id = id,
                    Title = dto.Title,
                    DirectorName = dto.DirectorName,
                    ReleaseYear = dto.ReleaseYear,
                    Genre = dto.Genre,
                    Description = dto.Description,
                    PosterStream = posterStream,
                    PosterExtension = posterExtension
                };

                var isUpdated = await _sender.Send(
                    command,
                    cancellationToken);

                if (!isUpdated)
                {
                    return NotFound(new
                    {
                        message = $"Movie with ID {id} was not found."
                    });
                }

                return NoContent();
            }
            finally
            {
                if (posterStream != null)
                {
                    await posterStream.DisposeAsync();
                }
            }
        }

        #endregion


        #region Remove Movie

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMovie(int id,CancellationToken cancellationToken)
        {
            var command = new DeleteCommand
            {
                Id = id
            };

            var deletedMovieId = await _sender.Send(
                command,
                cancellationToken);

            if (deletedMovieId == 0)
            {
                return NotFound(
                    $"Movie with ID {id} was not found.");
            }

            return NoContent();
        }


        #region Get TMDB Movie Details And Reviews

        [HttpGet("{id:int}/tmdb")]
        public async Task<IActionResult> GetTmdbMovieDetails(
            int id,
            [FromQuery] int page = 1,
            CancellationToken cancellationToken = default)
        {
            if (page <= 0)
            {
                return BadRequest(new
                {
                    message = "Review page must be greater than zero."
                });
            }

            var query = new GetTmdbMovieDetailsQuery(
                id,
                page);

            var result = await _sender.Send(
                query,
                cancellationToken);

            if (result == null)
            {
                return NotFound(new
                {
                    message = $"Movie with ID {id} was not found."
                });
            }

            return Ok(result);
        }

        #endregion


        #endregion
    }
}
