using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Wardrobe.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GeneroTipoPrenda : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Genero",
                table: "TiposPrenda",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Hombre");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Genero",
                table: "TiposPrenda");
        }
    }
}
