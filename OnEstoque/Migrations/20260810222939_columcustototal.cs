using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnEstoque.Migrations
{
    /// <inheritdoc />
    public partial class columcustototal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "custototal",
                table: "estoquesfiliais",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "custototal",
                table: "estoquesfiliais");
        }
    }
}
