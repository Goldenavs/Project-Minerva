using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASI.Basecode.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIsEmailVerifiedToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEmailVerified",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { false, "$2a$11$K5mODBKTVQxKEMGMIU2qNOC2nGQxLPTAiLzFpEuyDm3N3v.XjpJLW" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "IsEmailVerified", "PasswordHash" },
                values: new object[] { false, "$2a$11$NpZdV0s6xePIXSrnNLnQXuD1Jk3dL6MkVNcXLhPdBqEaF6/KqYXCG" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEmailVerified",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "PasswordHash",
                value: "$2a$11$capUbvlx7T08WOj2phe/SuW2UwPAZvJOWEqOAb8WUPddt9J29barm");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "PasswordHash",
                value: "$2a$11$l1vcJWlLwAqmfhI9WrQ1POWrSBRx4eFLZRPIBbAmU.OJ7z7GyreFa");
        }
    }
}
