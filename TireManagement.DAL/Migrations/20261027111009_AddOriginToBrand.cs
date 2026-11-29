using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TireManagement.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddOriginToBrand : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CountryOfOrigin",
                table: "Brands",
                newName: "Origin");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Origin",
                table: "Brands",
                newName: "CountryOfOrigin");
        }
    }
}
