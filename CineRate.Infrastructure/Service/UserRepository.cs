
using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;
using CineRate.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CineRate.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        #region Fields

        private readonly CineRateDbContext _context;

        #endregion

        #region Ctor

        public UserRepository(CineRateDbContext context)
        {
            _context = context;
        }

        #endregion

        #region Get By Email

        public async Task<ApplicationUser?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken)
        {
            return await _context.ApplicationUsers
                .Include(user => user.Role)
                .FirstOrDefaultAsync(
                    user => user.Email == email,
                    cancellationToken);
        }

        #endregion

        #region Get By UserName

        public async Task<ApplicationUser?> GetByUserNameAsync(
            string userName,
            CancellationToken cancellationToken)
        {
            return await _context.ApplicationUsers
                .Include(user => user.Role)
                .FirstOrDefaultAsync(
                    user => user.UserName == userName,
                    cancellationToken);
        }

        #endregion

        #region Add User

        public async Task<ApplicationUser> AddAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            await _context.ApplicationUsers.AddAsync(
                user,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return user;
        }

    }

    #endregion
}