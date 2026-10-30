using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnEstoque.Migrations
{
    /// <inheritdoc />
    public partial class ConfInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "aprovacaostatus",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    status = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_aprovacaostatus", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "estoquestatus",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    status = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_estoquestatus", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "filiais",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false),
                    cnpj = table.Column<string>(type: "text", nullable: true),
                    nomefantasia = table.Column<string>(type: "text", nullable: true),
                    razaosocial = table.Column<string>(type: "text", nullable: true),
                    matriz = table.Column<bool>(type: "boolean", nullable: false),
                    cep = table.Column<string>(type: "text", nullable: true),
                    rua = table.Column<string>(type: "text", nullable: true),
                    numero = table.Column<string>(type: "text", nullable: true),
                    bairro = table.Column<string>(type: "text", nullable: true),
                    cidade = table.Column<string>(type: "text", nullable: true),
                    estado = table.Column<string>(type: "text", nullable: true),
                    complemento = table.Column<string>(type: "text", nullable: true),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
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
                    table.PrimaryKey("pk_filiais", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "fornecedores",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false),
                    nomefantasia = table.Column<string>(type: "text", nullable: false),
                    razaosocial = table.Column<string>(type: "text", nullable: false),
                    cnpj = table.Column<string>(type: "text", nullable: false),
                    cep = table.Column<string>(type: "text", nullable: true),
                    rua = table.Column<string>(type: "text", nullable: false),
                    numero = table.Column<string>(type: "text", nullable: false),
                    bairro = table.Column<string>(type: "text", nullable: false),
                    cidade = table.Column<string>(type: "text", nullable: false),
                    estado = table.Column<string>(type: "text", nullable: false),
                    complemento = table.Column<string>(type: "text", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    deletedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    deletedby = table.Column<int>(type: "integer", nullable: true),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fornecedores", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "movimentostipos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    movimento = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_movimentostipos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ordenscomprastatus",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    status = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ordenscomprastatus", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ordensexpedientestatus",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    status = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ordensexpedientestatus", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "perfis",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false),
                    nomeperfil = table.Column<string>(type: "text", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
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
                    table.PrimaryKey("pk_perfis", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "registers",
                columns: table => new
                {
                    tenantid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cnpj = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    razaosocial = table.Column<string>(type: "text", nullable: true),
                    nomefantasia = table.Column<string>(type: "text", nullable: true),
                    cep = table.Column<string>(type: "text", nullable: true),
                    rua = table.Column<string>(type: "text", nullable: true),
                    numero = table.Column<string>(type: "text", nullable: true),
                    bairro = table.Column<string>(type: "text", nullable: true),
                    cidade = table.Column<string>(type: "text", nullable: true),
                    estado = table.Column<string>(type: "text", nullable: true),
                    complemento = table.Column<string>(type: "text", nullable: true),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    login = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    celular = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    senha = table.Column<string>(type: "text", nullable: true),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    isaccepted = table.Column<bool>(type: "boolean", nullable: false),
                    acceptedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    deletedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    deletedby = table.Column<int>(type: "integer", nullable: true),
                    deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_registers", x => x.tenantid);
                });

            migrationBuilder.CreateTable(
                name: "telas",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codtela = table.Column<string>(type: "text", nullable: true),
                    nometela = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_telas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "unidadesmedidas",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false),
                    unmedida = table.Column<string>(type: "text", nullable: false),
                    descricao = table.Column<string>(type: "text", nullable: false),
                    fatorbase = table.Column<decimal>(type: "numeric", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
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
                    table.PrimaryKey("pk_unidadesmedidas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false),
                    filialid = table.Column<int>(type: "integer", nullable: true),
                    perfilid = table.Column<int>(type: "integer", nullable: false),
                    nome = table.Column<string>(type: "text", nullable: true),
                    login = table.Column<string>(type: "text", nullable: true),
                    senha = table.Column<string>(type: "text", nullable: true),
                    aprovaes = table.Column<bool>(type: "boolean", nullable: false),
                    aprovaoc = table.Column<bool>(type: "boolean", nullable: false),
                    aprovaoe = table.Column<bool>(type: "boolean", nullable: false),
                    veroutrasfiliais = table.Column<bool>(type: "boolean", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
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
                    table.PrimaryKey("pk_usuarios", x => x.id);
                    table.ForeignKey(
                        name: "FK_usuarios_filiais_filialid",
                        column: x => x.filialid,
                        principalTable: "filiais",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_usuarios_perfis_perfilid",
                        column: x => x.perfilid,
                        principalTable: "perfis",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "permissoes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    telaid = table.Column<int>(type: "integer", nullable: false),
                    idperfil = table.Column<int>(type: "integer", nullable: false),
                    codtela = table.Column<string>(type: "text", nullable: true),
                    ler = table.Column<bool>(type: "boolean", nullable: false),
                    salvar = table.Column<bool>(type: "boolean", nullable: false),
                    editar = table.Column<bool>(type: "boolean", nullable: false),
                    excluir = table.Column<bool>(type: "boolean", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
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
                    table.PrimaryKey("pk_permissoes", x => x.id);
                    table.ForeignKey(
                        name: "FK_permissoes_perfis_idperfil",
                        column: x => x.idperfil,
                        principalTable: "perfis",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_permissoes_telas_telaid",
                        column: x => x.telaid,
                        principalTable: "telas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "insumos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false),
                    nome = table.Column<string>(type: "text", nullable: false),
                    unidademedidaid = table.Column<int>(type: "integer", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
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
                    table.PrimaryKey("pk_insumos", x => x.id);
                    table.ForeignKey(
                        name: "FK_insumos_unidadesmedidas_unidademedidaid",
                        column: x => x.unidademedidaid,
                        principalTable: "unidadesmedidas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "movimentosestoque",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    filialid = table.Column<int>(type: "integer", nullable: false),
                    filialtransfid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false),
                    movimentotipoid = table.Column<int>(type: "integer", nullable: false),
                    motivo = table.Column<string>(type: "text", nullable: true),
                    aprovstatusid = table.Column<int>(type: "integer", nullable: false),
                    usuarioaprovadorid = table.Column<int>(type: "integer", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    deletedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    deletedby = table.Column<int>(type: "integer", nullable: true),
                    deleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_movimentosestoque", x => x.id);
                    table.ForeignKey(
                        name: "FK_movimentosestoque_aprovacaostatus_aprovstatusid",
                        column: x => x.aprovstatusid,
                        principalTable: "aprovacaostatus",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_movimentosestoque_filiais_filialid",
                        column: x => x.filialid,
                        principalTable: "filiais",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_movimentosestoque_filiais_filialtransfid",
                        column: x => x.filialtransfid,
                        principalTable: "filiais",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_movimentosestoque_movimentostipos_movimentotipoid",
                        column: x => x.movimentotipoid,
                        principalTable: "movimentostipos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_movimentosestoque_usuarios_usuarioaprovadorid",
                        column: x => x.usuarioaprovadorid,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "estoquesfiliais",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false),
                    filialid = table.Column<int>(type: "integer", nullable: false),
                    insumoid = table.Column<int>(type: "integer", nullable: false),
                    estoquestatusid = table.Column<int>(type: "integer", nullable: false),
                    quantidadeatual = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    customedio = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    custototal = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    estoqueminimo = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    estoqueideal = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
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
                    table.PrimaryKey("pk_estoquesfiliais", x => x.id);
                    table.ForeignKey(
                        name: "FK_estoquesfiliais_estoquestatus_estoquestatusid",
                        column: x => x.estoquestatusid,
                        principalTable: "estoquestatus",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_estoquesfiliais_filiais_filialid",
                        column: x => x.filialid,
                        principalTable: "filiais",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_estoquesfiliais_insumos_insumoid",
                        column: x => x.insumoid,
                        principalTable: "insumos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "insumosfornecedores",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tenantid = table.Column<int>(type: "integer", nullable: false),
                    codigo = table.Column<int>(type: "integer", nullable: false),
                    insumoid = table.Column<int>(type: "integer", nullable: false),
                    fornecedorid = table.Column<int>(type: "integer", nullable: false),
                    custo = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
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
                    table.PrimaryKey("pk_insumosfornecedores", x => x.id);
                    table.ForeignKey(
                        name: "FK_insumosfornecedores_fornecedores_fornecedorid",
                        column: x => x.fornecedorid,
                        principalTable: "fornecedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_insumosfornecedores_insumos_insumoid",
                        column: x => x.insumoid,
                        principalTable: "insumos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "movimentosestoqueitens",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    movimentosestoqueid = table.Column<int>(type: "integer", nullable: false),
                    insumoid = table.Column<int>(type: "integer", nullable: false),
                    fornecedorid = table.Column<int>(type: "integer", nullable: false),
                    unidademedidaid = table.Column<int>(type: "integer", nullable: false),
                    quantidade = table.Column<decimal>(type: "numeric", nullable: false),
                    quantidadeatual = table.Column<decimal>(type: "numeric", nullable: false),
                    valorunitario = table.Column<decimal>(type: "numeric", nullable: false),
                    custototal = table.Column<decimal>(type: "numeric", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    createdby = table.Column<int>(type: "integer", nullable: true),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    updatedby = table.Column<int>(type: "integer", nullable: true),
                    deletedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    deletedby = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_movimentosestoqueitens", x => x.id);
                    table.ForeignKey(
                        name: "FK_movimentosestoqueitens_insumos_insumoid",
                        column: x => x.insumoid,
                        principalTable: "insumos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_movimentosestoqueitens_movimentosestoque_movimentosestoqueid",
                        column: x => x.movimentosestoqueid,
                        principalTable: "movimentosestoque",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "aprovacaostatus",
                columns: new[] { "id", "status" },
                values: new object[,]
                {
                    { 1, "Pendente" },
                    { 2, "Aprovado" },
                    { 3, "Rejeitado" },
                    { 4, "Aguardando" },
                    { 5, "Cancelado" }
                });

            migrationBuilder.InsertData(
                table: "estoquestatus",
                columns: new[] { "id", "status" },
                values: new object[,]
                {
                    { 1, "Ideal" },
                    { 2, "Atenção" },
                    { 3, "Crítico" }
                });

            migrationBuilder.InsertData(
                table: "movimentostipos",
                columns: new[] { "id", "movimento" },
                values: new object[,]
                {
                    { 1, "Entrada" },
                    { 2, "Saida" },
                    { 3, "Retorno" },
                    { 4, "Ajuste" },
                    { 5, "Transferência" }
                });

            migrationBuilder.InsertData(
                table: "ordenscomprastatus",
                columns: new[] { "id", "status" },
                values: new object[,]
                {
                    { 1, "Pendente" },
                    { 2, "AReceber" },
                    { 3, "RecebidoParcial" },
                    { 4, "RecebidoTotal" },
                    { 5, "CanceladoTotal" },
                    { 6, "CanceladoParcial" }
                });

            migrationBuilder.InsertData(
                table: "ordensexpedientestatus",
                columns: new[] { "id", "status" },
                values: new object[,]
                {
                    { 1, "Pendente" },
                    { 2, "Aberto" },
                    { 3, "Fechado" }
                });

            migrationBuilder.InsertData(
                table: "telas",
                columns: new[] { "id", "codtela", "nometela" },
                values: new object[,]
                {
                    { 1, "HOME", "Home" },
                    { 2, "CAD_EMPRESA", "Cadastro de Empresa" },
                    { 3, "CAD_FILIAL", "Cadastro de Filial" },
                    { 4, "CAD_FORNECEDOR", "Cadastro de Fornecedor" },
                    { 5, "CAD_INSUMOS", "Cadastro de Insumos" },
                    { 6, "CAD_OC", "Cadastro de O.C" },
                    { 7, "CAD_OE", "Cadastro de O.E" },
                    { 8, "CAD_PERMISSOES", "Cadastro de Permissões" },
                    { 9, "CAD_USUARIOS", "Cadastro de Usuários" },
                    { 10, "CAD_UNIDADE_MEDIDA", "Cadastro de Unidade de Medida" },
                    { 11, "CAD_STATUS_OC", "Cadastro de Status O.C" },
                    { 12, "CAD_STATUS_OE", "Cadastro de Status O.E" },
                    { 13, "CAD_TIPO_MOVIMENTO", "Cadastro de Tipo de Movimento" },
                    { 14, "CAD_INSUMOS_FORNECEDOR", "Cadastro de Insumos do Fornecedor" },
                    { 15, "CAD_ESTOQUE", "Cadastro de Estoque" },
                    { 16, "CAD_MOVIMENTOS_ESTOQUE", "Cadastro de Movimentos de Estoque" }
                });

            migrationBuilder.CreateIndex(
                name: "ix_aprovacaostatus_id_status",
                table: "aprovacaostatus",
                columns: new[] { "id", "status" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_estoquesfiliais_estoquestatusid",
                table: "estoquesfiliais",
                column: "estoquestatusid");

            migrationBuilder.CreateIndex(
                name: "ix_estoquesfiliais_filialid",
                table: "estoquesfiliais",
                column: "filialid");

            migrationBuilder.CreateIndex(
                name: "ix_estoquesfiliais_insumoid",
                table: "estoquesfiliais",
                column: "insumoid");

            migrationBuilder.CreateIndex(
                name: "ix_estoquesfiliais_tenantid_codigo",
                table: "estoquesfiliais",
                columns: new[] { "tenantid", "codigo" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_estoquesfiliais_tenantid_filialid_insumoid",
                table: "estoquesfiliais",
                columns: new[] { "tenantid", "filialid", "insumoid" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_estoquesfiliais_tenantid_isactive_deleted",
                table: "estoquesfiliais",
                columns: new[] { "tenantid", "isactive", "deleted" });

            migrationBuilder.CreateIndex(
                name: "ix_estoquestatus_id_status",
                table: "estoquestatus",
                columns: new[] { "id", "status" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_filiais_tenantid_cnpj",
                table: "filiais",
                columns: new[] { "tenantid", "cnpj" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_filiais_tenantid_isactive_deleted",
                table: "filiais",
                columns: new[] { "tenantid", "isactive", "deleted" });

            migrationBuilder.CreateIndex(
                name: "ix_filiais_tenantid_matriz",
                table: "filiais",
                columns: new[] { "tenantid", "matriz" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_fornecedores_tenantid_cnpj",
                table: "fornecedores",
                columns: new[] { "tenantid", "cnpj" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_fornecedores_tenantid_codigo",
                table: "fornecedores",
                columns: new[] { "tenantid", "codigo" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_fornecedores_tenantid_isactive_deleted",
                table: "fornecedores",
                columns: new[] { "tenantid", "isactive", "deleted" });

            migrationBuilder.CreateIndex(
                name: "ix_fornecedores_tenantid_nomefantasia",
                table: "fornecedores",
                columns: new[] { "tenantid", "nomefantasia" });

            migrationBuilder.CreateIndex(
                name: "ix_fornecedores_tenantid_razaosocial",
                table: "fornecedores",
                columns: new[] { "tenantid", "razaosocial" });

            migrationBuilder.CreateIndex(
                name: "ix_insumos_tenantid_id_unidademedidaid",
                table: "insumos",
                columns: new[] { "tenantid", "id", "unidademedidaid" });

            migrationBuilder.CreateIndex(
                name: "ix_insumos_tenantid_isactive_deleted",
                table: "insumos",
                columns: new[] { "tenantid", "isactive", "deleted" });

            migrationBuilder.CreateIndex(
                name: "ix_insumos_tenantid_nome",
                table: "insumos",
                columns: new[] { "tenantid", "nome" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_insumos_unidademedidaid",
                table: "insumos",
                column: "unidademedidaid");

            migrationBuilder.CreateIndex(
                name: "ix_insumosfornecedores_fornecedorid",
                table: "insumosfornecedores",
                column: "fornecedorid");

            migrationBuilder.CreateIndex(
                name: "ix_insumosfornecedores_insumoid",
                table: "insumosfornecedores",
                column: "insumoid");

            migrationBuilder.CreateIndex(
                name: "ix_insumosfornecedores_tenantid_codigo",
                table: "insumosfornecedores",
                columns: new[] { "tenantid", "codigo" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_insumosfornecedores_tenantid_insumoid_fornecedorid",
                table: "insumosfornecedores",
                columns: new[] { "tenantid", "insumoid", "fornecedorid" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_insumosfornecedores_tenantid_isactive_deleted",
                table: "insumosfornecedores",
                columns: new[] { "tenantid", "isactive", "deleted" });

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoque_aprovstatusid",
                table: "movimentosestoque",
                column: "aprovstatusid");

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoque_filialid",
                table: "movimentosestoque",
                column: "filialid");

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoque_filialtransfid",
                table: "movimentosestoque",
                column: "filialtransfid");

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoque_movimentotipoid",
                table: "movimentosestoque",
                column: "movimentotipoid");

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoque_tenantid_codigo",
                table: "movimentosestoque",
                columns: new[] { "tenantid", "codigo" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoque_tenantid_filialid",
                table: "movimentosestoque",
                columns: new[] { "tenantid", "filialid" });

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoque_tenantid_filialid_aprovstatusid",
                table: "movimentosestoque",
                columns: new[] { "tenantid", "filialid", "aprovstatusid" });

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoque_tenantid_filialid_createdat",
                table: "movimentosestoque",
                columns: new[] { "tenantid", "filialid", "createdat" });

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoque_tenantid_filialid_filialtransfid",
                table: "movimentosestoque",
                columns: new[] { "tenantid", "filialid", "filialtransfid" });

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoque_tenantid_filialid_movimentotipoid",
                table: "movimentosestoque",
                columns: new[] { "tenantid", "filialid", "movimentotipoid" });

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoque_tenantid_filialid_usuarioaprovadorid",
                table: "movimentosestoque",
                columns: new[] { "tenantid", "filialid", "usuarioaprovadorid" });

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoque_usuarioaprovadorid",
                table: "movimentosestoque",
                column: "usuarioaprovadorid");

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoqueitens_insumoid",
                table: "movimentosestoqueitens",
                column: "insumoid");

            migrationBuilder.CreateIndex(
                name: "ix_movimentosestoqueitens_movimentosestoqueid",
                table: "movimentosestoqueitens",
                column: "movimentosestoqueid");

            migrationBuilder.CreateIndex(
                name: "ix_movimentostipos_id_movimento",
                table: "movimentostipos",
                columns: new[] { "id", "movimento" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ordenscomprastatus_id_status",
                table: "ordenscomprastatus",
                columns: new[] { "id", "status" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_ordensexpedientestatus_id_status",
                table: "ordensexpedientestatus",
                columns: new[] { "id", "status" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_perfis_tenantid_id",
                table: "perfis",
                columns: new[] { "tenantid", "id" });

            migrationBuilder.CreateIndex(
                name: "ix_perfis_tenantid_isactive_deleted",
                table: "perfis",
                columns: new[] { "tenantid", "isactive", "deleted" });

            migrationBuilder.CreateIndex(
                name: "ix_perfis_tenantid_nomeperfil",
                table: "perfis",
                columns: new[] { "tenantid", "nomeperfil" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_permissoes_idperfil",
                table: "permissoes",
                column: "idperfil");

            migrationBuilder.CreateIndex(
                name: "ix_permissoes_telaid",
                table: "permissoes",
                column: "telaid");

            migrationBuilder.CreateIndex(
                name: "ix_permissoes_tenantid_idperfil_telaid_codtela",
                table: "permissoes",
                columns: new[] { "tenantid", "idperfil", "telaid", "codtela" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_permissoes_tenantid_isactive_deleted",
                table: "permissoes",
                columns: new[] { "tenantid", "isactive", "deleted" });

            migrationBuilder.CreateIndex(
                name: "ix_registers_tenantid_cnpj",
                table: "registers",
                columns: new[] { "tenantid", "cnpj" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_registers_tenantid_email",
                table: "registers",
                columns: new[] { "tenantid", "email" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_registers_tenantid_isaccepted",
                table: "registers",
                columns: new[] { "tenantid", "isaccepted" });

            migrationBuilder.CreateIndex(
                name: "ix_registers_tenantid_login",
                table: "registers",
                columns: new[] { "tenantid", "login" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_telas_codtela",
                table: "telas",
                column: "codtela",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_unidadesmedidas_tenantid_isactive_deleted",
                table: "unidadesmedidas",
                columns: new[] { "tenantid", "isactive", "deleted" });

            migrationBuilder.CreateIndex(
                name: "ix_unidadesmedidas_tenantid_unmedida",
                table: "unidadesmedidas",
                columns: new[] { "tenantid", "unmedida" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_unidadesmedidas_tenantid_unmedida_descricao",
                table: "unidadesmedidas",
                columns: new[] { "tenantid", "unmedida", "descricao" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_filialid",
                table: "usuarios",
                column: "filialid");

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_perfilid",
                table: "usuarios",
                column: "perfilid");

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_tenantid_isactive_deleted",
                table: "usuarios",
                columns: new[] { "tenantid", "isactive", "deleted" });

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_tenantid_login",
                table: "usuarios",
                columns: new[] { "tenantid", "login" },
                unique: true,
                filter: "deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_tenantid_perfilid_filialid_login",
                table: "usuarios",
                columns: new[] { "tenantid", "perfilid", "filialid", "login" },
                unique: true,
                filter: "deleted = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "estoquesfiliais");

            migrationBuilder.DropTable(
                name: "insumosfornecedores");

            migrationBuilder.DropTable(
                name: "movimentosestoqueitens");

            migrationBuilder.DropTable(
                name: "ordenscomprastatus");

            migrationBuilder.DropTable(
                name: "ordensexpedientestatus");

            migrationBuilder.DropTable(
                name: "permissoes");

            migrationBuilder.DropTable(
                name: "registers");

            migrationBuilder.DropTable(
                name: "estoquestatus");

            migrationBuilder.DropTable(
                name: "fornecedores");

            migrationBuilder.DropTable(
                name: "insumos");

            migrationBuilder.DropTable(
                name: "movimentosestoque");

            migrationBuilder.DropTable(
                name: "telas");

            migrationBuilder.DropTable(
                name: "unidadesmedidas");

            migrationBuilder.DropTable(
                name: "aprovacaostatus");

            migrationBuilder.DropTable(
                name: "movimentostipos");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "filiais");

            migrationBuilder.DropTable(
                name: "perfis");
        }
    }
}
