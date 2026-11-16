using System;
using OnEstoque.Services;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace OnEstoque.Migrations
{
    /// <inheritdoc />
    public partial class FluxoOrdensExpedienteSecoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ordensexpediente",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    filialid = table.Column<int>(type: "integer", nullable: false),
                    ordemexpedientestatusid = table.Column<int>(type: "integer", nullable: false),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    observacao = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: false),
                    aprovadoat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    aprovadoby = table.Column<int>(type: "integer", nullable: true),
                    fechadoat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    fechadoby = table.Column<int>(type: "integer", nullable: true),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ordensexpediente", x => x.id);
                    table.UniqueConstraint("ak_ordensexpediente_tenantid_id", x => new { x.tenantid, x.id });
                    table.ForeignKey(
                        name: "FK_ordensexpediente_filiais_filialid",
                        column: x => x.filialid,
                        principalTable: "filiais",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordensexpediente_ordensexpedientestatus_ordemexpedientestat~",
                        column: x => x.ordemexpedientestatusid,
                        principalTable: "ordensexpedientestatus",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "secoes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    filialid = table.Column<int>(type: "integer", nullable: false),
                    descricao = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    deleted = table.Column<bool>(type: "boolean", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: false),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_secoes", x => x.id);
                    table.UniqueConstraint("ak_secoes_tenantid_id", x => new { x.tenantid, x.id });
                    table.ForeignKey(
                        name: "FK_secoes_filiais_filialid",
                        column: x => x.filialid,
                        principalTable: "filiais",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ordensexpedienteevento",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    ordemexpedienteid = table.Column<int>(type: "integer", nullable: false),
                    tipo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    dados = table.Column<string>(type: "jsonb", nullable: false),
                    snapshot = table.Column<string>(type: "jsonb", nullable: false),
                    motivo = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    estornodeid = table.Column<Guid>(type: "uuid", nullable: true),
                    movimentosestoqueid = table.Column<int>(type: "integer", nullable: true),
                    usuarioid = table.Column<int>(type: "integer", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ordensexpedienteevento", x => x.id);
                    table.ForeignKey(
                        name: "FK_ordensexpedienteevento_movimentosestoque_movimentosestoqueid",
                        column: x => x.movimentosestoqueid,
                        principalTable: "movimentosestoque",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordensexpedienteevento_ordensexpediente_tenantid_ordemexped~",
                        columns: x => new { x.tenantid, x.ordemexpedienteid },
                        principalTable: "ordensexpediente",
                        principalColumns: new[] { "tenantid", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordensexpedienteevento_ordensexpedienteevento_estornodeid",
                        column: x => x.estornodeid,
                        principalTable: "ordensexpedienteevento",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ordensexpedienteitem",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    ordemexpedienteid = table.Column<int>(type: "integer", nullable: false),
                    secaoid = table.Column<int>(type: "integer", nullable: false),
                    insumoid = table.Column<int>(type: "integer", nullable: false),
                    saldoinicial = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    solicitado = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    atendido = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    falta = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    abastecimentos = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    transferenciasrecebidas = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    transferenciasenviadas = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    devolucoes = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    perdas = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ajustes = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    devolucaofinal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    permanencia = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    perdafinal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    motivoperdafinal = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    consumo = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    customedio = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ordensexpedienteitem", x => x.id);
                    table.CheckConstraint("ck_oe_item", "saldoinicial >= 0 AND solicitado >= 0 AND atendido >= 0 AND falta >= 0 AND (consumo IS NULL OR consumo >= 0) AND (permanencia IS NULL OR permanencia >= 0)");
                    table.ForeignKey(
                        name: "FK_ordensexpedienteitem_insumos_insumoid",
                        column: x => x.insumoid,
                        principalTable: "insumos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordensexpedienteitem_ordensexpediente_tenantid_ordemexpedie~",
                        columns: x => new { x.tenantid, x.ordemexpedienteid },
                        principalTable: "ordensexpediente",
                        principalColumns: new[] { "tenantid", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordensexpedienteitem_secoes_tenantid_secaoid",
                        columns: x => new { x.tenantid, x.secaoid },
                        principalTable: "secoes",
                        principalColumns: new[] { "tenantid", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ordensexpedientesecao",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    ordemexpedienteid = table.Column<int>(type: "integer", nullable: false),
                    secaoid = table.Column<int>(type: "integer", nullable: false),
                    conferida = table.Column<bool>(type: "boolean", nullable: false),
                    conferidaat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    conferidaby = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ordensexpedientesecao", x => x.id);
                    table.ForeignKey(
                        name: "FK_ordensexpedientesecao_ordensexpediente_tenantid_ordemexpedi~",
                        columns: x => new { x.tenantid, x.ordemexpedienteid },
                        principalTable: "ordensexpediente",
                        principalColumns: new[] { "tenantid", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ordensexpedientesecao_secoes_tenantid_secaoid",
                        columns: x => new { x.tenantid, x.secaoid },
                        principalTable: "secoes",
                        principalColumns: new[] { "tenantid", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "secoeshistorico",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    secaoid = table.Column<int>(type: "integer", nullable: false),
                    usuarioid = table.Column<int>(type: "integer", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    snapshot = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_secoeshistorico", x => x.id);
                    table.ForeignKey(
                        name: "FK_secoeshistorico_secoes_tenantid_secaoid",
                        columns: x => new { x.tenantid, x.secaoid },
                        principalTable: "secoes",
                        principalColumns: new[] { "tenantid", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "secoessaldos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    filialid = table.Column<int>(type: "integer", nullable: false),
                    secaoid = table.Column<int>(type: "integer", nullable: false),
                    insumoid = table.Column<int>(type: "integer", nullable: false),
                    quantidade = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    customedio = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_secoessaldos", x => x.id);
                    table.CheckConstraint("ck_secao_saldo", "quantidade >= 0 AND customedio >= 0");
                    table.ForeignKey(
                        name: "FK_secoessaldos_insumos_insumoid",
                        column: x => x.insumoid,
                        principalTable: "insumos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_secoessaldos_secoes_tenantid_secaoid",
                        columns: x => new { x.tenantid, x.secaoid },
                        principalTable: "secoes",
                        principalColumns: new[] { "tenantid", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ordensexpedientestatus",
                columns: new[] { "id", "status" },
                values: new object[] { 4, "Cancelado" });

            migrationBuilder.InsertData(
                table: "telas",
                columns: new[] { "id", "codtela", "nometela" },
                values: new object[] { 17, "CAD_SECOES", "Cadastro de Seções" });

            migrationBuilder.CreateIndex(
                name: "ix_ordensexpediente_filialid",
                table: "ordensexpediente",
                column: "filialid");

            migrationBuilder.CreateIndex(
                name: "ix_ordensexpediente_ordemexpedientestatusid",
                table: "ordensexpediente",
                column: "ordemexpedientestatusid");

            migrationBuilder.CreateIndex(
                name: "ix_ordensexpediente_tenantid_codigo",
                table: "ordensexpediente",
                columns: new[] { "tenantid", "codigo" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ux_oe_aberta",
                table: "ordensexpediente",
                columns: new[] { "tenantid", "filialid" },
                unique: true,
                filter: "deleted = false AND ordemexpedientestatusid IN (1, 2)");

            migrationBuilder.CreateIndex(
                name: "ix_ordensexpedienteevento_estornodeid",
                table: "ordensexpedienteevento",
                column: "estornodeid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ordensexpedienteevento_movimentosestoqueid",
                table: "ordensexpedienteevento",
                column: "movimentosestoqueid");

            migrationBuilder.CreateIndex(
                name: "ix_ordensexpedienteevento_tenantid_ordemexpedienteid_createdat",
                table: "ordensexpedienteevento",
                columns: new[] { "tenantid", "ordemexpedienteid", "createdat" });

            migrationBuilder.CreateIndex(
                name: "ix_ordensexpedienteitem_insumoid",
                table: "ordensexpedienteitem",
                column: "insumoid");

            migrationBuilder.CreateIndex(
                name: "ix_ordensexpedienteitem_tenantid_ordemexpedienteid_secaoid_ins~",
                table: "ordensexpedienteitem",
                columns: new[] { "tenantid", "ordemexpedienteid", "secaoid", "insumoid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ordensexpedienteitem_tenantid_secaoid",
                table: "ordensexpedienteitem",
                columns: new[] { "tenantid", "secaoid" });

            migrationBuilder.CreateIndex(
                name: "ix_ordensexpedientesecao_tenantid_ordemexpedienteid_secaoid",
                table: "ordensexpedientesecao",
                columns: new[] { "tenantid", "ordemexpedienteid", "secaoid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ordensexpedientesecao_tenantid_secaoid",
                table: "ordensexpedientesecao",
                columns: new[] { "tenantid", "secaoid" });

            migrationBuilder.CreateIndex(
                name: "ix_secoes_filialid",
                table: "secoes",
                column: "filialid");

            migrationBuilder.CreateIndex(
                name: "ix_secoes_tenantid_codigo",
                table: "secoes",
                columns: new[] { "tenantid", "codigo" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_secoes_tenantid_filialid_descricao",
                table: "secoes",
                columns: new[] { "tenantid", "filialid", "descricao" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_secoes_tenantid_isactive_deleted",
                table: "secoes",
                columns: new[] { "tenantid", "isactive", "deleted" });

            migrationBuilder.CreateIndex(
                name: "ix_secoeshistorico_tenantid_secaoid",
                table: "secoeshistorico",
                columns: new[] { "tenantid", "secaoid" });

            migrationBuilder.CreateIndex(
                name: "ix_secoessaldos_insumoid",
                table: "secoessaldos",
                column: "insumoid");

            migrationBuilder.CreateIndex(
                name: "ix_secoessaldos_tenantid_filialid_secaoid_insumoid",
                table: "secoessaldos",
                columns: new[] { "tenantid", "filialid", "secaoid", "insumoid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_secoessaldos_tenantid_secaoid",
                table: "secoessaldos",
                columns: new[] { "tenantid", "secaoid" });
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("secoes"));
            migrationBuilder.Sql(TriggerHelper.CreateCodigoTriggerSql("ordensexpediente"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("secoes"));
            migrationBuilder.Sql(TriggerHelper.DropCodigoTriggerSql("ordensexpediente"));
            migrationBuilder.DropTable(
                name: "ordensexpedienteevento");

            migrationBuilder.DropTable(
                name: "ordensexpedienteitem");

            migrationBuilder.DropTable(
                name: "ordensexpedientesecao");

            migrationBuilder.DropTable(
                name: "secoeshistorico");

            migrationBuilder.DropTable(
                name: "secoessaldos");

            migrationBuilder.DropTable(
                name: "ordensexpediente");

            migrationBuilder.DropTable(
                name: "secoes");

            migrationBuilder.DeleteData(
                table: "ordensexpedientestatus",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "telas",
                keyColumn: "id",
                keyValue: 17);
        }
    }
}
