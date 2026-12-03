using CineRate.Domain.Entities;

namespace CineRate.Application.Common.Interfaces
{
    public interface IMovieReviewRepository
    {
        #region Get

        Task<MovieReview?> GetByIdAsync(
            int reviewId,
            CancellationToken cancellationToken);

        Task<MovieReview?> GetByMovieAndUserAsync(
            int movieId,
            int userId,
            CancellationToken cancellationToken);

        Task<List<MovieReview>> GetByMovieIdAsync(
            int movieId,
            int page,
            int pageSize,
            CancellationToken cancellationToken);

        #endregion

        #region Add

        Task AddAsync(
            MovieReview review,
            CancellationToken cancellationToken);

        #endregion

        #region Save

        Task SaveChangesAsync(
            CancellationToken cancellationToken);

        #endregion

        #region Movie Exists

        Task<bool> MovieExistsAsync(
            int movieId,
            CancellationToken cancellationToken);

        #endregion

        #region Review Summary

        Task<int> GetReviewCountAsync(
            int movieId,
            CancellationToken cancellationToken);

        Task<double> GetAverageRatingAsync(
            int movieId,
            CancellationToken cancellationToken);

        Task DeleteAsync(
            MovieReview review,
            CancellationToken cancellationToken);

        #endregion
    }
}