using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineRate.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTmdbMovieId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TmdbMovieId",
                table: "Movies",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TmdbMovieId",
                table: "Movies");
        }
    }
}
