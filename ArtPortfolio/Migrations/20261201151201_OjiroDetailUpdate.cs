using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtPortfolio.Migrations
{
    /// <inheritdoc />
    public partial class OjiroDetailUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Artworks",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImagePath",
                value: "/images/artworks/s_ojiro.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Artworks",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImagePath",
                value: "/images/artworks/s_ojiro.jpg");
        }
    }
}
