using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OnEstoque.Migrations
{
    /// <inheritdoc />
    public partial class FluxoOrdensCompra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ordemcompraitemid",
                table: "movimentosestoqueitens",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ordenscompra",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    filialid = table.Column<int>(type: "integer", nullable: false),
                    fornecedorid = table.Column<int>(type: "integer", nullable: false),
                    ordemcomprastatusid = table.Column<int>(type: "integer", nullable: false),
                    historico = table.Column<string>(type: "text", nullable: true),
                    observacao = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    aprovadoat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    aprovadoby = table.Column<int>(type: "integer", nullable: true),
                    fechadoat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    fechadoby = table.Column<int>(type: "integer", nullable: true),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    deletedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    deletedby = table.Column<int>(type: "integer", nullable: true),
                    deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ordenscompra", x => x.id);
                    table.UniqueConstraint("ak_ordenscompra_tenantid_id", x => new { x.tenantid, x.id });
                    table.ForeignKey(
                        name: "FK_ordenscompra_filiais_filialid",
                        column: x => x.filialid,
                        principalTable: "filiais",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordenscompra_fornecedores_fornecedorid",
                        column: x => x.fornecedorid,
                        principalTable: "fornecedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordenscompra_ordenscomprastatus_ordemcomprastatusid",
                        column: x => x.ordemcomprastatusid,
                        principalTable: "ordenscomprastatus",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ordenscomprahistorico",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    ordemcompraid = table.Column<int>(type: "integer", nullable: false),
                    acao = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    requesthash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    movimentosestoqueid = table.Column<int>(type: "integer", nullable: true),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ordenscomprahistorico", x => x.id);
                    table.ForeignKey(
                        name: "FK_ordenscomprahistorico_movimentosestoque_movimentosestoqueid",
                        column: x => x.movimentosestoqueid,
                        principalTable: "movimentosestoque",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordenscomprahistorico_ordenscompra_tenantid_ordemcompraid",
                        columns: x => new { x.tenantid, x.ordemcompraid },
                        principalTable: "ordenscompra",
                        principalColumns: new[] { "tenantid", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ordenscompraitem",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ordemcompraid = table.Column<int>(type: "integer", nullable: false),
                    insumoid = table.Column<int>(type: "integer", nullable: false),
                    quantidadesolicitada = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    quantidaderecebida = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    precounitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    conferido = table.Column<bool>(type: "boolean", nullable: false),
                    cancelado = table.Column<bool>(type: "boolean", nullable: false),
                    conferidoat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    conferidoby = table.Column<int>(type: "integer", nullable: true),
                    observacao = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    deletedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    deletedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ordenscompraitem", x => x.id);
                    table.CheckConstraint("ck_ocitem_cancelado", "NOT cancelado OR (conferido AND quantidaderecebida = 0)");
                    table.CheckConstraint("ck_ocitem_quantidades", "quantidadesolicitada > 0 AND quantidaderecebida >= 0 AND precounitario >= 0");
                    table.ForeignKey(
                        name: "FK_ordenscompraitem_insumos_insumoid",
                        column: x => x.insumoid,
                        principalTable: "insumos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordenscompraitem_ordenscompra_tenantid_ordemcompraid",
                        columns: x => new { x.tenantid, x.ordemcompraid },
                        principalTable: "ordenscompra",
                        principalColumns: new[] { "tenantid", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            // Este tipo já existe em instalações que receberam o cadastro antes do snapshot do EF.
            migrationBuilder.Sql("INSERT INTO movimentostipos (id, movimento) VALUES (10, 'Retorno Transf.') ON CONFLICT (id) DO NOTHING;");

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoqueitens_ordemcompraitemid",
                table: "movimentosestoqueitens",
                column: "ordemcompraitemid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ordenscompra_filialid",
                table: "ordenscompra",
                column: "filialid");

            migrationBuilder.CreateIndex(
                name: "ix_ordenscompra_fornecedorid",
                table: "ordenscompra",
                column: "fornecedorid");

            migrationBuilder.CreateIndex(
                name: "ix_ordenscompra_ordemcomprastatusid",
                table: "ordenscompra",
                column: "ordemcomprastatusid");

            migrationBuilder.CreateIndex(
                name: "ix_ordenscompra_tenantid_codigo",
                table: "ordenscompra",
                columns: new[] { "tenantid", "codigo" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_ordenscompra_tenantid_filialid_ordemcomprastatusid_createdat",
                table: "ordenscompra",
                columns: new[] { "tenantid", "filialid", "ordemcomprastatusid", "createdat" });

            migrationBuilder.CreateIndex(
                name: "ix_ordenscomprahistorico_movimentosestoqueid",
                table: "ordenscomprahistorico",
                column: "movimentosestoqueid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ordenscomprahistorico_tenantid_ordemcompraid_createdat",
                table: "ordenscomprahistorico",
                columns: new[] { "tenantid", "ordemcompraid", "createdat" });

            migrationBuilder.CreateIndex(
                name: "ix_ordenscompraitem_insumoid",
                table: "ordenscompraitem",
                column: "insumoid");

            migrationBuilder.CreateIndex(
                name: "ix_ordenscompraitem_tenantid_codigo",
                table: "ordenscompraitem",
                columns: new[] { "tenantid", "codigo" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_ordenscompraitem_tenantid_isactive_deleted",
                table: "ordenscompraitem",
                columns: new[] { "tenantid", "isactive", "deleted" });

            migrationBuilder.CreateIndex(
                name: "ix_ordenscompraitem_tenantid_ordemcompraid_insumoid",
                table: "ordenscompraitem",
                columns: new[] { "tenantid", "ordemcompraid", "insumoid" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.AddForeignKey(
                name: "FK_movimentosestoqueitens_ordenscompraitem_ordemcompraitemid",
                table: "movimentosestoqueitens",
                column: "ordemcompraitemid",
                principalTable: "ordenscompraitem",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
            migrationBuilder.Sql(OnEstoque.Services.TriggerHelper.CreateCodigoTriggerSql("ordenscompra"));
            migrationBuilder.Sql(OnEstoque.Services.TriggerHelper.CreateCodigoTriggerSql("ordenscompraitem"));
            // Códigos por tenant também são gerados na entrada de estoque de cada sessão.
            migrationBuilder.Sql(OnEstoque.Services.TriggerHelper.DropCodigoTriggerSql("movimentosestoque"));
            migrationBuilder.Sql(OnEstoque.Services.TriggerHelper.CreateCodigoTriggerSql("movimentosestoque"));
            migrationBuilder.Sql(OnEstoque.Services.TriggerHelper.DropCodigoTriggerSql("estoquesfiliais"));
            migrationBuilder.Sql(OnEstoque.Services.TriggerHelper.CreateCodigoTriggerSql("estoquesfiliais"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(OnEstoque.Services.TriggerHelper.DropCodigoTriggerSql("ordenscompraitem"));
            migrationBuilder.Sql(OnEstoque.Services.TriggerHelper.DropCodigoTriggerSql("ordenscompra"));
            migrationBuilder.DropForeignKey(
                name: "FK_movimentosestoqueitens_ordenscompraitem_ordemcompraitemid",
                table: "movimentosestoqueitens");

            migrationBuilder.DropTable(
                name: "ordenscomprahistorico");

            migrationBuilder.DropTable(
                name: "ordenscompraitem");

            migrationBuilder.DropTable(
                name: "ordenscompra");

            migrationBuilder.DropIndex(
                name: "ix_movimentosestoqueitens_ordemcompraitemid",
                table: "movimentosestoqueitens");

            migrationBuilder.DropColumn(
                name: "ordemcompraitemid",
                table: "movimentosestoqueitens");
        }
    }
}
