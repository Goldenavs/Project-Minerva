using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ASI.Basecode.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedDefaultAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Address", "CreatedAt", "Email", "EmailTokenExpiry", "EmailVerificationToken", "FailedLoginCount", "FirstName", "IsActive", "LastLoginAt", "LastName", "PasswordHash", "PasswordResetToken", "PasswordTokenExpiry", "PhoneNumber", "Role", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), null, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), "admin@minerva.local", null, null, 0, "System", true, null, "Admin", "$2a$11$K5mODBKTVQxKEMGMIU2qNOC2nGQxLPTAiLzFpEuyDm3N3v.XjpJLW", null, null, null, 1, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("22222222-2222-2222-2222-222222222222"), null, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), "student@minerva.local", null, null, 0, "Regular", true, null, "Student", "$2a$11$NpZdV0s6xePIXSrnNLnQXuD1Jk3dL6MkVNcXLhPdBqEaF6/KqYXCG", null, null, null, 0, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));
        }
    }
}
