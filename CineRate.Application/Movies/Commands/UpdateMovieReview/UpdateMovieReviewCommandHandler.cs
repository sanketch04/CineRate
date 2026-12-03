using CineRate.Application.Common.Interfaces;
using MediatR;

namespace CineRate.Application.Movies.Commands.UpdateMovieReview
{
    public class UpdateMovieReviewCommandHandler
        : IRequestHandler<UpdateMovieReviewCommand, bool>
    {
        #region Fields

        private readonly IMovieReviewRepository _reviewRepository;
        private readonly ICacheService _cacheService;

        #endregion

        #region Ctor

        public UpdateMovieReviewCommandHandler(
            IMovieReviewRepository reviewRepository,
            ICacheService cacheService)
        {
            _reviewRepository = reviewRepository;
            _cacheService = cacheService;
        }

        #endregion

        #region Handle

        public async Task<bool> Handle(
            UpdateMovieReviewCommand request,
            CancellationToken cancellationToken)
        {
            #region Get Review

            var review = await _reviewRepository.GetByIdAsync(
                request.ReviewId,
                cancellationToken);

            if (review == null)
                return false;

            #endregion

            #region Validate Ownership

            if (review.UserId != request.UserId)
            {
                throw new UnauthorizedAccessException(
                    "You can only update your own review.");
            }

            #endregion

            #region Validate

            if (request.Rating < 1 || request.Rating > 5)
            {
                throw new ArgumentException(
                    "Rating must be between 1 and 5.");
            }

            if (string.IsNullOrWhiteSpace(request.Comment))
            {
                throw new ArgumentException(
                    "Review comment is required.");
            }

            if (request.Comment.Length > 1000)
            {
                throw new ArgumentException(
                    "Review comment cannot exceed 1000 characters.");
            }

            #endregion

            #region Update Review

            review.Rating = request.Rating;
            review.Comment = request.Comment;
            review.UpdatedAtUtc = DateTime.UtcNow;

            await _reviewRepository.SaveChangesAsync(
                cancellationToken);

            #endregion

            #region Invalidate Cache

            await _cacheService.RemoveAsync(
                $"reviews:movie:{review.MovieId}",
                cancellationToken);

            #endregion

            return true;
        }

        #endregion
    }
}