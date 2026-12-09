using System.Security.Claims;
using CineRate.Application.Common.DTOs.MovieReviews;
using CineRate.Application.Movies.Commands.AddMovieReview;
using CineRate.Application.Movies.Commands.UpdateMovieReview;
using CineRate.Application.Movies.Commands.DeleteMovieReview;
using CineRate.Application.Movies.Queries.GetMovieReviews;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineRate.API.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize]
    public class MovieReviewsController : ControllerBase
    {
        #region Fields

        private readonly ISender _sender;

        #endregion

        #region Ctor

        public MovieReviewsController(ISender sender)
        {
            _sender = sender;
        }

        #endregion

        #region Get Movie Reviews


        [AllowAnonymous]
        [HttpGet("movies/{movieId:int}/reviews")]
        public async Task<IActionResult> GetMovieReviews(int movieId,[FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var response = await _sender.Send(
                new GetMovieReviewsQuery
                {
                    MovieId = movieId,
                    Page = page,
                    PageSize = pageSize
                },
                cancellationToken);

            return Ok(response);
        }

        #endregion

        #region Add Review


        //[AllowAnonymous]
        [HttpPost("movies/{movieId:int}/reviews")]
        public async Task<IActionResult> AddReview(
            int movieId,
            [FromBody] CreateMovieReviewDto dto,
            CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();

            var response = await _sender.Send(
                new AddMovieReviewCommand
                {
                    MovieId = movieId,
                    UserId = userId,
                    Rating = dto.Rating,
                    Comment = dto.Comment
                },
                cancellationToken);

            return Ok(response);
        }

        #endregion

        #region Update Review

        //[Authorize]
        [HttpPut("reviews/{reviewId:int}")]
        public async Task<IActionResult> UpdateReview(
            int reviewId,
            [FromBody] CreateMovieReviewDto dto,
            CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();

            var result = await _sender.Send(
                new UpdateMovieReviewCommand
                {
                    ReviewId = reviewId,
                    UserId = userId,
                    Rating = dto.Rating,
                    Comment = dto.Comment
                },
                cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }

        #endregion

        #region Delete Review
        [HttpDelete("reviews/{reviewId:int}")]

        public async Task<IActionResult> DeleteReview(int reviewId,CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();

            var result = await _sender.Send(
                new DeleteMovieReviewCommand
                {
                    ReviewId = reviewId,
                    UserId = userId
                },
                cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }

        #endregion

        #region Get Current User Id

        private int GetCurrentUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                         ?? User.FindFirstValue("sub");

            if (!int.TryParse(userId, out var parsedUserId))
            {
                throw new UnauthorizedAccessException(
                    "Authenticated user ID is missing or invalid.");
            }

            return parsedUserId;
        }

        #endregion
    }
}