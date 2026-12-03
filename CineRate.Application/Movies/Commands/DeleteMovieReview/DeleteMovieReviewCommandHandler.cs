using CineRate.Application.Common.Interfaces;
using MediatR;

namespace CineRate.Application.Movies.Commands.DeleteMovieReview
{
    public class DeleteMovieReviewCommandHandler
        : IRequestHandler<DeleteMovieReviewCommand, bool>
    {
        #region Fields

        private readonly IMovieReviewRepository _reviewRepository;
        private readonly ICacheService _cacheService;

        #endregion

        #region Ctor

        public DeleteMovieReviewCommandHandler(
            IMovieReviewRepository reviewRepository,
            ICacheService cacheService)
        {
            _reviewRepository = reviewRepository;
            _cacheService = cacheService;
        }

        #endregion

        #region Handle

        public async Task<bool> Handle(
            DeleteMovieReviewCommand request,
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
                    "You can only delete your own review.");
            }

            #endregion

            #region Delete Review

            var movieId = review.MovieId;

            await _reviewRepository.DeleteAsync(
                review,
                cancellationToken);

            await _reviewRepository.SaveChangesAsync(
                cancellationToken);

            #endregion

            #region Invalidate Cache

            await _cacheService.RemoveAsync(
                $"reviews:movie:{movieId}",
                cancellationToken);

            #endregion

            return true;
        }

        #endregion
    }
}