using Microsoft.EntityFrameworkCore.Migrations;

namespace OnEstoque.Services
{
    public static class TriggerHelper
    {
        public static string CreateCodigoTriggerSql(string tableName)
        {
            return $@"
        CREATE OR REPLACE FUNCTION gerar_codigo_{tableName}()
        RETURNS TRIGGER AS $$
        DECLARE
            max_codigo INT;
        BEGIN
            SELECT COALESCE(MAX(codigo), 0) + 1
            INTO max_codigo
            FROM {tableName}
            WHERE tenantid = NEW.tenantid;

            NEW.codigo := max_codigo;
            RETURN NEW;
        END;
        $$ LANGUAGE plpgsql;

        CREATE TRIGGER trg_{tableName}_codigo
        BEFORE INSERT ON {tableName}
        FOR EACH ROW
        EXECUTE FUNCTION gerar_codigo_{tableName}();
        ";
        }

        public static string DropCodigoTriggerSql(string tableName)
        {
            return $@"
            DROP TRIGGER IF EXISTS trg_{tableName}_codigo ON {tableName};
            DROP FUNCTION IF EXISTS gerar_codigo_{tableName};
            ";
        }
    }

    //copiar para a migration
    public partial class AddCodigoTriggers : Migration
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
