
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace CineRate.Infrastructure.Migrations
{
    public partial class AddRoleTableAndUserRoleId : Migration
    {
        #region Up

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            #region Create Roles Table

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(
                        type: "int",
                        nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    Name = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false),

                    CreatedAtUtc = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false),

                    UpdatedAtUtc = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            #endregion

            #region Insert Default Roles

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[]
                {
                    "Id",
                    "CreatedAtUtc",
                    "Name",
                    "UpdatedAtUtc"
                },
                values: new object[,]
                {
                    {
                        1,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "Admin",
                        null
                    },
                    {
                        2,
                        new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                        "User",
                        null
                    }
                });

            #endregion

            #region Add RoleId Column

            migrationBuilder.AddColumn<int>(
                name: "RoleId",
                table: "ApplicationUsers",
                type: "int",
                nullable: true);

            #endregion

            #region Map Existing Users

            migrationBuilder.Sql(@"
                UPDATE Users
                SET RoleId = Roles.Id
                FROM ApplicationUsers AS Users
                INNER JOIN Roles
                    ON Roles.Name = Users.Role;
            ");

            #endregion

            #region Make RoleId Required

            migrationBuilder.AlterColumn<int>(
                name: "RoleId",
                table: "ApplicationUsers",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            #endregion

            #region Create Indexes

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationUsers_RoleId",
                table: "ApplicationUsers",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            #endregion

            #region Create Foreign Key

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationUsers_Roles_RoleId",
                table: "ApplicationUsers",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            #endregion

            #region Remove Old Role Column

            migrationBuilder.DropColumn(
                name: "Role",
                table: "ApplicationUsers");

            #endregion
        }

        #endregion

        #region Down

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationUsers_Roles_RoleId",
                table: "ApplicationUsers");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationUsers_RoleId",
                table: "ApplicationUsers");

            migrationBuilder.DropIndex(
                name: "IX_Roles_Name",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "RoleId",
                table: "ApplicationUsers");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "ApplicationUsers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "User");

            migrationBuilder.DropTable(
                name: "Roles");
        }

        #endregion
    }
}
