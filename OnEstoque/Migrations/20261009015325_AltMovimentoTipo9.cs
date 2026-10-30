using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnEstoque.Migrations
{
    /// <inheritdoc />
    public partial class AltMovimentoTipo9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "movimentostipos",
                columns: new[] { "id", "movimento" },
                values: new object[] { 9, "Entrada Transf." });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "movimentostipos",
                keyColumn: "id",
                keyValue: 9);
        }
    }
}
