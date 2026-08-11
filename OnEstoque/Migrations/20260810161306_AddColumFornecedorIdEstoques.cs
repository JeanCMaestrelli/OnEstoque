using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnEstoque.Migrations
{
    /// <inheritdoc />
    public partial class AddColumFornecedorIdEstoques : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_estoquesfiliais_tenantid_filialid_insumofornecedorid",
                table: "estoquesfiliais");

            migrationBuilder.AddColumn<int>(
                name: "fornecedorid",
                table: "estoquesfiliais",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "ix_estoquesfiliais_fornecedorid",
                table: "estoquesfiliais",
                column: "fornecedorid");

            migrationBuilder.CreateIndex(
                name: "ix_estoquesfiliais_tenantid_filialid_fornecedorid_insumofornec~",
                table: "estoquesfiliais",
                columns: new[] { "tenantid", "filialid", "fornecedorid", "insumofornecedorid" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.AddForeignKey(
                name: "FK_estoquesfiliais_fornecedores_fornecedorid",
                table: "estoquesfiliais",
                column: "fornecedorid",
                principalTable: "fornecedores",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_estoquesfiliais_fornecedores_fornecedorid",
                table: "estoquesfiliais");

            migrationBuilder.DropIndex(
                name: "ix_estoquesfiliais_fornecedorid",
                table: "estoquesfiliais");

            migrationBuilder.DropIndex(
                name: "ix_estoquesfiliais_tenantid_filialid_fornecedorid_insumofornec~",
                table: "estoquesfiliais");

            migrationBuilder.DropColumn(
                name: "fornecedorid",
                table: "estoquesfiliais");

            migrationBuilder.CreateIndex(
                name: "ix_estoquesfiliais_tenantid_filialid_insumofornecedorid",
                table: "estoquesfiliais",
                columns: new[] { "tenantid", "filialid", "insumofornecedorid" },
                unique: true,
                filter: "deleted = false");
        }
    }
}
