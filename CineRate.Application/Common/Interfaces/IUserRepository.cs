using CineRate.Domain.Entities;

namespace CineRate.Application.Common.Interfaces
{
    public interface IUserRepository
    {
        #region Get User

        Task<ApplicationUser?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken);

        Task<ApplicationUser?> GetByUserNameAsync(
            string userName,
            CancellationToken cancellationToken);

        #endregion

        #region Create User

        Task<ApplicationUser> AddAsync(
            ApplicationUser user,
            CancellationToken cancellationToken);

        #endregion
    }
}