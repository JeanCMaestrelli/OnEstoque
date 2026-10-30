using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnEstoque.Migrations
{
    /// <inheritdoc />
    public partial class AltMovimentosTipos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "movimentostipos",
                keyColumn: "id",
                keyValue: 3,
                column: "movimento",
                value: "Retorno OE");

            migrationBuilder.UpdateData(
                table: "movimentostipos",
                keyColumn: "id",
                keyValue: 7,
                column: "movimento",
                value: "Ent. Parcial OC");

            migrationBuilder.InsertData(
                table: "movimentostipos",
                columns: new[] { "id", "movimento" },
                values: new object[] { 8, "Saída OE" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "movimentostipos",
                keyColumn: "id",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "movimentostipos",
                keyColumn: "id",
                keyValue: 3,
                column: "movimento",
                value: "Retorno");

            migrationBuilder.UpdateData(
                table: "movimentostipos",
                keyColumn: "id",
                keyValue: 7,
                column: "movimento",
                value: "Entrada  OC");
        }
    }
}
