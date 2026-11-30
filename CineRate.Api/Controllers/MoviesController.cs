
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
        private readonly IPosterStorageService _posterStorageService;

        #endregion

        #region Ctor

        public MoviesController(
            ISender sender,
            IPosterStorageService posterStorageService)
        {
            _sender = sender;
            _posterStorageService = posterStorageService;
        }

        #endregion

        #region Create Movie

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateMovie(
            [FromForm] CreateMovieDto dto,
            CancellationToken cancellationToken)
        {
            string? posterUrl = null;

            if (dto.Poster != null && dto.Poster.Length > 0)
            {
                var allowedExtensions = new[]
                {
                    ".jpg",
                    ".jpeg",
                    ".png",
                    ".webp"
                };

                var fileExtension = Path.GetExtension(
                    dto.Poster.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest(new
                    {
                        message = "Only JPG, JPEG, PNG, and WEBP poster images are allowed."
                    });
                }

                await using var posterStream =
                    dto.Poster.OpenReadStream();

                posterUrl = await _posterStorageService.SavePosterAsync(
                    posterStream,
                    fileExtension,
                    cancellationToken);
            }

            var command = new CreateMovieCommand
            {
                Title = dto.Title,
                DirectorName = dto.DirectorName,
                ReleaseYear = dto.ReleaseYear,
                Genre = dto.Genre,
                Description = dto.Description,
                PosterUrl = posterUrl
            };

            var movieId = await _sender.Send(command,cancellationToken);

            return Created($"/api/movies/{movieId}",
                new
                {
                    id = movieId,
                    posterUrl,
                    message = "Movie created successfully."
                });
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
        public async Task<IActionResult> UpdateMovie(int id,[FromForm] CreateMovieDto dto,
            CancellationToken cancellationToken)
        {
            string? posterUrl = null;

            if (dto.Poster != null && dto.Poster.Length > 0)
            {
                var allowedExtensions = new[]
                {
                    ".jpg",
                    ".jpeg",
                    ".png",
                    ".webp"
                };

                var extension = Path.GetExtension(
                    dto.Poster.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    return BadRequest(
                        "Only JPG, JPEG, PNG and WEBP posters are allowed.");
                }

                await using var posterStream =
                    dto.Poster.OpenReadStream();

                posterUrl = await _posterStorageService.SavePosterAsync(
                    posterStream,
                    extension,
                    cancellationToken);
            }

            var command = new UpdateMovieCommand
            {
                Id = id,
                Title = dto.Title,
                DirectorName = dto.DirectorName,
                ReleaseYear = dto.ReleaseYear,
                Genre = dto.Genre,
                Description = dto.Description,
                PosterUrl = posterUrl
            };

            var isUpdated = await _sender.Send(
                command,
                cancellationToken);

            if (!isUpdated)
            {
                return NotFound(
                    $"Movie with ID {id} was not found.");
            }

            return NoContent();
        }

        #endregion

        #region Delete Movie

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMovie(
            int id,
            CancellationToken cancellationToken)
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
