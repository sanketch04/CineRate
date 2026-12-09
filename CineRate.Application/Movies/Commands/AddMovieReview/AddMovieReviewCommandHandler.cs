using CineRate.Application.Common.DTOs.MovieReviews;
using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;
using MediatR;

namespace CineRate.Application.Movies.Commands.AddMovieReview
{
    public class AddMovieReviewCommandHandler
        : IRequestHandler<AddMovieReviewCommand, MovieReviewResponseDto>
    {
        #region Fields

        private readonly IMovieReviewRepository _reviewRepository;
        private readonly ICacheService _cacheService;

        #endregion

        #region Ctor

        public AddMovieReviewCommandHandler(
            IMovieReviewRepository reviewRepository,
            ICacheService cacheService)
        {
            _reviewRepository = reviewRepository;
            _cacheService = cacheService;
        }

        #endregion

        #region Handle

        public async Task<MovieReviewResponseDto> Handle(
            AddMovieReviewCommand request,
            CancellationToken cancellationToken)
        {
            #region Validation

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

            #region Check Movie

            var movieExists = await _reviewRepository.MovieExistsAsync(
                request.MovieId,
                cancellationToken);

            if (!movieExists)
            {
                throw new KeyNotFoundException(
                    "Movie was not found.");
            }

            #endregion

            #region Check Existing Review

            var existingReview =
                await _reviewRepository.GetByMovieAndUserAsync(
                    request.MovieId,
                    request.UserId,
                    cancellationToken);

            if (existingReview != null)
            {
                throw new InvalidOperationException(
                    "You have already reviewed this movie. Update your existing review.");
            }

            #endregion

            #region Create Review

            var review = new MovieReview
            {
                MovieId = request.MovieId,
                UserId = request.UserId,
                Rating = request.Rating,
                Comment = request.Comment,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _reviewRepository.AddAsync(
                review,
                cancellationToken);

            await _reviewRepository.SaveChangesAsync(
                cancellationToken);

            #endregion

            #region Invalidate Cache

            var versionKey = $"reviews:movie:{request.MovieId}:version";

            var currentVersion = await _cacheService.GetAsync<int>(
                versionKey,
                cancellationToken);

            await _cacheService.SetAsync(
                versionKey,
                currentVersion + 1,
                TimeSpan.FromDays(30),
                cancellationToken);

            #endregion

            #region Get Saved Review

            var savedReview = await _reviewRepository.GetByIdAsync(review.Id,cancellationToken);

            #endregion

            #region Map Response

            return new MovieReviewResponseDto
            {
                Id = review.Id,
                MovieId = review.MovieId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAtUtc = review.CreatedAtUtc,
                UpdatedAtUtc = review.UpdatedAtUtc,

                User = new ReviewUserDto
                {
                    Id = savedReview!.User.Id,
                    DisplayName = savedReview.User.DisplayName,
                    ProfileImageUrl = savedReview.User.ProfileImageUrl
                }
            };

            #endregion
        }

        #endregion
    }
}