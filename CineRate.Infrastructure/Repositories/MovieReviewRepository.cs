using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;
using CineRate.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CineRate.Infrastructure.Repositories
{
    public class MovieReviewRepository : IMovieReviewRepository
    {
        #region Fields

        private readonly CineRateDbContext _context;

        #endregion

        #region Ctor

        public MovieReviewRepository(CineRateDbContext context)
        {
            _context = context;
        }

        #endregion

        #region Get By Id

        public async Task<MovieReview?> GetByIdAsync(
            int reviewId,
            CancellationToken cancellationToken)
        {
            return await _context.MovieReviews
                .Include(review => review.User)
                .FirstOrDefaultAsync(
                    review => review.Id == reviewId,
                    cancellationToken);
        }

        #endregion

        #region Get By Movie And User

        public async Task<MovieReview?> GetByMovieAndUserAsync(
            int movieId,
            int userId,
            CancellationToken cancellationToken)
        {
            return await _context.MovieReviews
                .FirstOrDefaultAsync(
                    review =>
                        review.MovieId == movieId &&
                        review.UserId == userId,
                    cancellationToken);
        }

        #endregion

        #region Get By Movie Id

        public async Task<List<MovieReview>> GetByMovieIdAsync(
            int movieId,
            int page,
            int pageSize,
            CancellationToken cancellationToken)
        {
            return await _context.MovieReviews
                .AsNoTracking()
                .Include(review => review.User)
                .Where(review => review.MovieId == movieId)
                .OrderByDescending(review => review.CreatedAtUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
        }

        #endregion

        #region Add

        public async Task AddAsync(
            MovieReview review,
            CancellationToken cancellationToken)
        {
            await _context.MovieReviews.AddAsync(
                review,
                cancellationToken);
        }

        #endregion

        #region Save Changes

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        #endregion

        #region Movie Exists

        public async Task<bool> MovieExistsAsync(
            int movieId,
            CancellationToken cancellationToken)
        {
            return await _context.Movies
                .AnyAsync(
                    movie => movie.Id == movieId,
                    cancellationToken);
        }

        #endregion

        #region Review Count

        public async Task<int> GetReviewCountAsync(
            int movieId,
            CancellationToken cancellationToken)
        {
            return await _context.MovieReviews
                .CountAsync(
                    review => review.MovieId == movieId,
                    cancellationToken);
        }

        #endregion

        #region Average Rating

        public async Task<double> GetAverageRatingAsync(
            int movieId,
            CancellationToken cancellationToken)
        {
            var average = await _context.MovieReviews
                .Where(review => review.MovieId == movieId)
                .Select(review => (double?)review.Rating)
                .AverageAsync(cancellationToken);

            return average ?? 0;
        }


        #endregion

        #region Delete

        public Task DeleteAsync(
            MovieReview review,
            CancellationToken cancellationToken)
        {
            _context.MovieReviews.Remove(review);

            return Task.CompletedTask;
        }

        #endregion
    }
}