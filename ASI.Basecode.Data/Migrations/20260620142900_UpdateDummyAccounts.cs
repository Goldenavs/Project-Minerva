using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASI.Basecode.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDummyAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "Email", "IsEmailVerified", "PasswordHash" },
                values: new object[] { "admin@admin.com", true, "$2a$11$FZrWL3nHzpkLqTh20AZlwOP0s/dqzoSMJb4QBkCcguCiLO/4.QyCm" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "Email", "IsEmailVerified", "LastName", "PasswordHash" },
                values: new object[] { "member@member.com", true, "Member", "$2a$11$pw4yJXIxNdXrp84zV3bSJe/Fe8IRIis30wMPkHNVK3y/jZSRLo4Tq" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "Email", "IsEmailVerified", "PasswordHash" },
                values: new object[] { "admin@minerva.local", false, "$2a$11$K5mODBKTVQxKEMGMIU2qNOC2nGQxLPTAiLzFpEuyDm3N3v.XjpJLW" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "Email", "IsEmailVerified", "LastName", "PasswordHash" },
                values: new object[] { "student@minerva.local", false, "Student", "$2a$11$NpZdV0s6xePIXSrnNLnQXuD1Jk3dL6MkVNcXLhPdBqEaF6/KqYXCG" });
        }
    }
}
