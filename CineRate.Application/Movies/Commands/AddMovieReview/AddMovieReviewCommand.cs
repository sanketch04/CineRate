using CineRate.Application.Common.DTOs.MovieReviews;
using MediatR;

namespace CineRate.Application.Movies.Commands.AddMovieReview
{
    public class AddMovieReviewCommand
        : IRequest<MovieReviewResponseDto>
    {
        #region Properties

        public int MovieId { get; set; }

        public int UserId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        #endregion
    }
}