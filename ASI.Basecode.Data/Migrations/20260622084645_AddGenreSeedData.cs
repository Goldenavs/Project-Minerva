using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ASI.Basecode.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGenreSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Novels, short stories, and imaginative narratives", "Fiction", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Factual works based on real events and information", "Non-Fiction", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Natural sciences, physics, biology, and chemistry", "Science", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Historical accounts, world events, and civilizations", "History", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Life stories of notable individuals", "Biography", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Computing, engineering, and digital innovation", "Technology", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc), "Timeless and enduring literary works", "Classics", new DateTime(2026, 6, 19, 0, 0, 0, 0, DateTimeKind.Utc) }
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
        }
    }
}
