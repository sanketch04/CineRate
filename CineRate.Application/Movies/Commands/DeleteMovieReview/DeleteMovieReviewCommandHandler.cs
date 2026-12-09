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

            var versionKey = $"reviews:movie:{movieId}:version";

            var currentVersion = await _cacheService.GetAsync<int>(
                versionKey,
                cancellationToken);

            await _cacheService.SetAsync(
                versionKey,
                currentVersion + 1,
                TimeSpan.FromDays(30),
                cancellationToken);

            #endregion

            return true;
        }

        #endregion
    }
}