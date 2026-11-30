using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;
using CineRate.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CineRate.Infrastructure.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        #region Fields

        private readonly CineRateDbContext _context;

        #endregion

        #region Ctor

        public MovieRepository(CineRateDbContext context)
        {
            _context = context;
        }

        #endregion

        #region Create

        public async Task<Movie> AddAsync(Movie movie,CancellationToken cancellationToken)
        {
            await _context.Movies.AddAsync(movie,cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return movie;
        }

        #endregion

        #region Get By Id
        public async Task<Movie?> GetByIdAsync(int id,CancellationToken cancellationToken)
        {
            return await _context.Movies
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
        }

        #endregion

        #region GetAll
        public async Task<List<Movie>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Movies
                .AsNoTracking()
                .OrderBy(m=>m.Id)
                .ToListAsync();
        }

        #endregion

        #region UpdateAsync
        public async Task UpdateAsync(Movie movie,CancellationToken cancellationToken)
        {
            _context.Movies.Update(movie);

            await _context.SaveChangesAsync(cancellationToken);
        }

        #endregion

        #region DeleteAsync
        public async Task DeleteAsync(Movie  movie, CancellationToken cancellationToken)
        {
            _context.Movies.Remove(movie);

            await _context.SaveChangesAsync(cancellationToken);
        }

        #endregion
    }
}
