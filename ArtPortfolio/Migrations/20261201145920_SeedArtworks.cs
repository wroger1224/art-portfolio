using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ArtPortfolio.Migrations
{
    /// <inheritdoc />
    public partial class SeedArtworks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Artworks",
                columns: new[] { "Id", "CreatedAt", "Description", "ImagePath", "IsFeatured", "Medium", "Title", "Year" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Our family dog Tucker, an Irishdoodle", "/images/artworks/dp_tucker.jpg", true, "Digital Painting", "Tucker Portrait", 2026 },
                    { 2, new DateTime(2026, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Stipple drawing of a cicada", "/images/artworks/s_cicada.jpg", false, "Pen and Ink", "Cicada Stipple", 2022 },
                    { 3, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Ojiro from My Hero Academia", "/images/artworks/s_ojiro.jpg", false, "Digital Sketch", "Ojiro from MHA", 2022 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Artworks",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Artworks",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Artworks",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
