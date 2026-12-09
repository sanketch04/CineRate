
using CineRate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineRate.Infrastructure.Persistence
{
    public class CineRateDbContext : DbContext
    {
        #region Ctor

        public CineRateDbContext(
            DbContextOptions<CineRateDbContext> options) : base(options)
        {
        }

        #endregion

        #region DbSets

        public DbSet<Movie> Movies { get; set; }

        public DbSet<MovieReview> MovieReviews { get; set; }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        #endregion

        #region OnModelCreating

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region Role Configuration

            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("Roles");

                entity.HasKey(role => role.Id);

                entity.Property(role => role.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasIndex(role => role.Name)
                    .IsUnique();

                entity.HasMany(role => role.Users)
                    .WithOne(user => user.Role)
                    .HasForeignKey(user => user.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    Id = 1,
                    Name = "Admin"
                },
                new Role
                {
                    Id = 2,
                    Name = "User"
                }
            );

            #endregion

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


            #region RefreshToken Configuration

            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.ToTable("RefreshTokens");

                entity.HasKey(token => token.Id);

                entity.Property(token => token.TokenHash)
                    .IsRequired()
                    .HasMaxLength(64);

                entity.Property(token => token.ExpiresAtUtc)
                    .IsRequired();

                entity.Property(token => token.RevokedAtUtc);

                entity.Property(token => token.ReplacedByTokenHash)
                    .HasMaxLength(64);

                #region Token Hash Index

                entity.HasIndex(token => token.TokenHash)
                    .IsUnique();

                #endregion

                #region User Relationship

                entity.HasOne(token => token.User)
                    .WithMany(user => user.RefreshTokens)
                    .HasForeignKey(token => token.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                #endregion
            });

            #endregion

        }

        #endregion
    }
}
