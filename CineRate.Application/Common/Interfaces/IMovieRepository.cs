using CineRate.Domain.Entities;

namespace CineRate.Application.Common.Interfaces
{
    public interface IMovieRepository
    {
        #region Create

        Task<Movie> AddAsync(Movie movie,CancellationToken cancellationToken);

        #endregion

        #region Get By Id

        Task<Movie?> GetByIdAsync(int id,CancellationToken cancellationToken);

        #endregion
        #region Get All

        Task<List<Movie>> GetAllAsync(CancellationToken cancellationToken);

        #endregion

        #region Update
        Task UpdateAsync(Movie movie,CancellationToken cancellationToken);
        #endregion

        #region Delete 
        Task DeleteAsync(Movie movie, CancellationToken cancellationToken);
        #endregion
    }
}
