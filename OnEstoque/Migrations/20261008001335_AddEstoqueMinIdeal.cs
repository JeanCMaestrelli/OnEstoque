using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnEstoque.Migrations
{
    /// <inheritdoc />
    public partial class AddEstoqueMinIdeal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "estoqueideal",
                table: "insumos",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "estoqueminimo",
                table: "insumos",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "estoqueideal",
                table: "insumos");

            migrationBuilder.DropColumn(
                name: "estoqueminimo",
                table: "insumos");
        }
    }
}
