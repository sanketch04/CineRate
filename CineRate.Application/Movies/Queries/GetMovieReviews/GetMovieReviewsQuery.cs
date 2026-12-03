using CineRate.Application.Common.DTOs.MovieReviews;
using MediatR;

namespace CineRate.Application.Movies.Queries.GetMovieReviews
{
    public class GetMovieReviewsQuery
        : IRequest<MovieReviewListResponseDto>
    {
        #region Properties

        public int MovieId { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        #endregion
    }
}