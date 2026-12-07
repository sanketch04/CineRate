using CineRate.Application.Common.DTOs.MovieReviews;
using CineRate.Application.Common.Interfaces;
using MediatR;

namespace CineRate.Application.Movies.Queries.GetMovieReviews
{
    public class GetMovieReviewsQueryHandler : IRequestHandler<GetMovieReviewsQuery, MovieReviewListResponseDto>
    {
        #region Fields

        private readonly IMovieReviewRepository _reviewRepository;
        private readonly ICacheService _cacheService;

        #endregion

        #region Ctor

        public GetMovieReviewsQueryHandler(
            IMovieReviewRepository reviewRepository,
            ICacheService cacheService)
        {
            _reviewRepository = reviewRepository;
            _cacheService = cacheService;
        }

        #endregion

        #region Handle

        public async Task<MovieReviewListResponseDto> Handle(
            GetMovieReviewsQuery request,
            CancellationToken cancellationToken)
        {
            #region Validate

            if (request.Page < 1)
                request.Page = 1;

            if (request.PageSize < 1 || request.PageSize > 50)
                request.PageSize = 10;

            #endregion

            #region Cache Key

            var cacheKey =
                $"reviews:movie:{request.MovieId}:page:{request.Page}:size:{request.PageSize}";

            #endregion

            #region Check Cache

            var cachedResponse = await _cacheService
                .GetAsync<MovieReviewListResponseDto>(
                    cacheKey,
                    cancellationToken);

            if (cachedResponse != null)
            {
                return cachedResponse;
            }

            #endregion

            #region Get Reviews

            var reviews = await _reviewRepository.GetByMovieIdAsync(
                request.MovieId,
                request.Page,
                request.PageSize,
                cancellationToken);

            #endregion

            #region Get Summary

            var totalReviews = await _reviewRepository.GetReviewCountAsync(
                request.MovieId,
                cancellationToken);

            var averageRating = await _reviewRepository.GetAverageRatingAsync(
                request.MovieId,
                cancellationToken);

            #endregion

            #region Map Response

            var response = new MovieReviewListResponseDto
            {
                MovieId = request.MovieId,
                AverageRating = Math.Round(averageRating, 1),
                TotalReviews = totalReviews,
                Page = request.Page,
                PageSize = request.PageSize,

                Reviews = reviews.Select(review =>
                    new MovieReviewResponseDto
                    {
                        Id = review.Id,
                        MovieId = review.MovieId,
                        Rating = review.Rating,
                        Comment = review.Comment,
                        CreatedAtUtc = review.CreatedAtUtc,
                        UpdatedAtUtc = review.UpdatedAtUtc,

                        User = new ReviewUserDto
                        {
                            Id = review.User.Id,
                            DisplayName = review.User.DisplayName,
                            ProfileImageUrl = review.User.ProfileImageUrl
                        }
                    }).ToList()
            };

            #endregion

            #region Save To Cache

            await _cacheService.SetAsync(
                cacheKey,
                response,
                TimeSpan.FromMinutes(5),
                cancellationToken);

            #endregion

            return response;
        }

        #endregion
    }
}