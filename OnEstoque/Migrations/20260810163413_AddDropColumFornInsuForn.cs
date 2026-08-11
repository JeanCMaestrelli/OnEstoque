using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnEstoque.Migrations
{
    /// <inheritdoc />
    public partial class AddDropColumFornInsuForn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_estoquesfiliais_fornecedores_fornecedorid",
                table: "estoquesfiliais");

            migrationBuilder.DropForeignKey(
                name: "FK_estoquesfiliais_insumosfornecedores_insumofornecedorid",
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

            migrationBuilder.RenameColumn(
                name: "insumofornecedorid",
                table: "estoquesfiliais",
                newName: "insumoid");

            migrationBuilder.RenameIndex(
                name: "ix_estoquesfiliais_insumofornecedorid",
                table: "estoquesfiliais",
                newName: "ix_estoquesfiliais_insumoid");

            migrationBuilder.CreateIndex(
                name: "ix_estoquesfiliais_tenantid_filialid_insumoid",
                table: "estoquesfiliais",
                columns: new[] { "tenantid", "filialid", "insumoid" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.AddForeignKey(
                name: "FK_estoquesfiliais_insumos_insumoid",
                table: "estoquesfiliais",
                column: "insumoid",
                principalTable: "insumos",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_estoquesfiliais_insumos_insumoid",
                table: "estoquesfiliais");

            migrationBuilder.DropIndex(
                name: "ix_estoquesfiliais_tenantid_filialid_insumoid",
                table: "estoquesfiliais");

            migrationBuilder.RenameColumn(
                name: "insumoid",
                table: "estoquesfiliais",
                newName: "insumofornecedorid");

            migrationBuilder.RenameIndex(
                name: "ix_estoquesfiliais_insumoid",
                table: "estoquesfiliais",
                newName: "ix_estoquesfiliais_insumofornecedorid");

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

            migrationBuilder.AddForeignKey(
                name: "FK_estoquesfiliais_insumosfornecedores_insumofornecedorid",
                table: "estoquesfiliais",
                column: "insumofornecedorid",
                principalTable: "insumosfornecedores",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
