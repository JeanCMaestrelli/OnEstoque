using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnEstoque.Migrations
{
    /// <inheritdoc />
    public partial class AddIdOCIdOE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "idoc",
                table: "movimentosestoque",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "idoe",
                table: "movimentosestoque",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "movimentostipos",
                columns: new[] { "id", "movimento" },
                values: new object[,]
                {
                    { 6, "Entrada OC" },
                    { 7, "Entrada  OC" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "movimentostipos",
                keyColumn: "id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "movimentostipos",
                keyColumn: "id",
                keyValue: 7);

            migrationBuilder.DropColumn(
                name: "idoc",
                table: "movimentosestoque");

            migrationBuilder.DropColumn(
                name: "idoe",
                table: "movimentosestoque");
        }
    }
}
