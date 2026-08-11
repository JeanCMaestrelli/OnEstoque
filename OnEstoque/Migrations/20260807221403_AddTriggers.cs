using Microsoft.EntityFrameworkCore.Migrations;
using OnEstoque.Services;

#nullable disable

namespace OnEstoque.Migrations
{
    /// <inheritdoc />
    public partial class AddTriggers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("filiais"));
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("usuarios"));
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("perfis"));
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("unidadesmedidas"));
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("ordensexpedientestatus"));
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("ordenscomprastatus"));
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("movimentostipos"));
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("insumos"));
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("fornecedores"));
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("insumosfornecedores"));
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("EstoquesFiliais"));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("filiais"));
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("usuarios"));
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("perfis"));
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("unidadesmedidas"));
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("ordensexpedientestatus"));
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("ordenscomprastatus"));
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("movimentostipos"));
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("insumos"));
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("fornecedores"));
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("insumosfornecedores"));
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("EstoquesFiliais"));
        }
    }
}
