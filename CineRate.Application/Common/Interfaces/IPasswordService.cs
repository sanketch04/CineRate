using CineRate.Domain.Entities;

namespace CineRate.Application.Common.Interfaces
{
    public interface IPasswordService
    {
        #region Hash Password

        string HashPassword(
            ApplicationUser user,
            string password);

        #endregion

        #region Verify Password

        bool VerifyPassword(
            ApplicationUser user,
            string passwordHash,
            string password);

        #endregion
    }
}