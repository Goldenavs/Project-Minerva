using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ASI.Basecode.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedGenres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), null, "Fiction", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), null, "Non-Fiction", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), null, "Mystery", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), null, "Fantasy", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), null, "Science Fiction", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), null, "Biography", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), null, "History", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), null, "Romance", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), null, "Horror", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), null, "Thriller", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 11, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), null, "Self-Help", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 12, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), null, "Poetry", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 12);
        }
    }
}
