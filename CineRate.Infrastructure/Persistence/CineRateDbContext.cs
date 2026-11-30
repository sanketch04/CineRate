
using CineRate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineRate.Infrastructure.Persistence
{
    public class CineRateDbContext : DbContext
    {
        #region DbSets

        public DbSet<Movie> Movies { get; set; }

        #endregion

        #region Ctor

        public CineRateDbContext(DbContextOptions<CineRateDbContext> options): base(options)
        {
        }

        #endregion
    }
}
