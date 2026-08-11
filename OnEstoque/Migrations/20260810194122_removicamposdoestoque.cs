using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnEstoque.Migrations
{
    /// <inheritdoc />
    public partial class removicamposdoestoque : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "custototalizado",
                table: "estoquesfiliais");

            migrationBuilder.RenameColumn(
                name: "custounitario",
                table: "estoquesfiliais",
                newName: "customedio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "customedio",
                table: "estoquesfiliais",
                newName: "custounitario");

            migrationBuilder.AddColumn<decimal>(
                name: "custototalizado",
                table: "estoquesfiliais",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
