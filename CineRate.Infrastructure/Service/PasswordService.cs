using CineRate.Application.Common.Interfaces;
using CineRate.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CineRate.Infrastructure.Services
{
    public class PasswordService : IPasswordService
    {
        #region Fields

        private readonly PasswordHasher<ApplicationUser> _passwordHasher;

        #endregion

        #region Ctor

        public PasswordService()
        {
            _passwordHasher = new PasswordHasher<ApplicationUser>();
        }

        #endregion

        #region Hash Password

        public string HashPassword(
            ApplicationUser user,
            string password)
        {
            return _passwordHasher.HashPassword(user, password);
        }

        #endregion

        #region Verify Password

        public bool VerifyPassword(
            ApplicationUser user,
            string passwordHash,
            string password)
        {
            var result = _passwordHasher.VerifyHashedPassword(
                user,
                passwordHash,
                password);

            return result != PasswordVerificationResult.Failed;
        }

        #endregion
    }
}