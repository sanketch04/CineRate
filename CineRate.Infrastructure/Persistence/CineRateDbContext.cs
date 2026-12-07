using CineRate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineRate.Infrastructure.Persistence
{
    public class CineRateDbContext : DbContext
    {
        #region Ctor

        public CineRateDbContext(DbContextOptions<CineRateDbContext> options) : base(options)
        {
        }

        #endregion

        #region DbSets

        public DbSet<Movie> Movies { get; set; }

        public DbSet<MovieReview> MovieReviews { get; set; }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        #endregion


        #region OnModelCreating

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region ApplicationUser Configuration

            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("ApplicationUsers");

                entity.HasKey(user => user.Id);

                entity.Property(user => user.UserName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(user => user.Email)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.Property(user => user.DisplayName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(user => user.PasswordHash)
                    .IsRequired();

                entity.Property(user => user.ProfileImageUrl)
                    .HasMaxLength(500);

                entity.HasIndex(user => user.UserName)
                    .IsUnique();

                entity.HasIndex(user => user.Email)
                    .IsUnique();
            });

            #endregion

            #region MovieReview Configuration

            modelBuilder.Entity<MovieReview>(entity =>
            {
                entity.ToTable("MovieReviews", table =>
                {
                    table.HasCheckConstraint(
                        "CK_MovieReviews_Rating",
                        "[Rating] >= 1 AND [Rating] <= 5");
                });

                entity.HasKey(review => review.Id);

                entity.Property(review => review.Rating)
                    .IsRequired();

                entity.Property(review => review.Comment)
                    .IsRequired()
                    .HasMaxLength(1000);

                #region Movie Relationship

                entity.HasOne(review => review.Movie)
                    .WithMany(movie => movie.Reviews)
                    .HasForeignKey(review => review.MovieId)
                    .OnDelete(DeleteBehavior.Cascade);

                #endregion

                #region User Relationship

                entity.HasOne(review => review.User)
                    .WithMany(user => user.MovieReviews)
                    .HasForeignKey(review => review.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                #endregion

                #region Unique Review

                entity.HasIndex(review => new
                {
                    review.MovieId,
                    review.UserId
                })
                    .IsUnique();

                #endregion
            });

            #endregion
        }

        #endregion
    }
}