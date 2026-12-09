using CineRate.API.Helpers;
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
using Microsoft.AspNetCore.Authorization;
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

        public MoviesController(ISender sender)
        {
            _sender = sender;
        }

        #endregion

        #region Create Movie

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateMovie([FromForm] CreateMovieDto dto,
            CancellationToken cancellationToken)
        {
            await using var posterUpload = PosterUploadHelper.Prepare(dto.Poster);

            if (!posterUpload.IsValid)
            {
                return BadRequest(new
                {
                    message = posterUpload.ErrorMessage
                });
            }

            var command = new CreateMovieCommand
            {
                Title = dto.Title,
                DirectorName = dto.DirectorName,
                ReleaseYear = dto.ReleaseYear,
                Genre = dto.Genre,
                Description = dto.Description,
                PosterStream = posterUpload.PosterStream,
                PosterExtension = posterUpload.PosterExtension
            };

            var movieId = await _sender.Send(command,cancellationToken);

            return Created($"/api/movies/{movieId}",
                new
                {
                    id = movieId,
                    message = "Movie created successfully."
                });
        }

        #endregion


        #region Get Movie By Id

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetMovieById(int id, CancellationToken cancellationToken)
        {
            var query = new GetMovieByIdQuery(id);

            var movie = await _sender.Send(query, cancellationToken);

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

            var movies = await _sender.Send(query, cancellationToken);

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
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateMovie(int id,[FromForm] CreateMovieDto dto,
            CancellationToken cancellationToken)
        {
            await using var posterUpload =
                PosterUploadHelper.Prepare(dto.Poster);

            if (!posterUpload.IsValid)
            {
                return BadRequest(new
                {
                    message = posterUpload.ErrorMessage
                });
            }

            var command = new UpdateMovieCommand
            {
                Id = id,
                Title = dto.Title,
                DirectorName = dto.DirectorName,
                ReleaseYear = dto.ReleaseYear,
                Genre = dto.Genre,
                Description = dto.Description,
                PosterStream = posterUpload.PosterStream,
                PosterExtension = posterUpload.PosterExtension
            };

            var isUpdated = await _sender.Send(command,cancellationToken);

            if (!isUpdated)
            {
                return NotFound(new
                {
                    message = $"Movie with ID {id} was not found."
                });
            }

            return NoContent();
        }

        #endregion


        #region Remove Movie

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteMovie(int id, CancellationToken cancellationToken)
        {
            var command = new DeleteCommand
            {
                Id = id
            };

            var deletedMovieId = await _sender.Send(command,cancellationToken);

            if (deletedMovieId == 0)
            {
                return NotFound(
                    $"Movie with ID {id} was not found.");
            }

            return NoContent();
        }


        #region Get TMDB Movie Details And Reviews

        //<summary> TMDB movie details and reviews </summary>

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
