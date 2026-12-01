using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionVentasApp.Migrations
{
    /// <inheritdoc />
    public partial class AgregarBorradoLogico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clientes_CodigoUnico",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Asesores_CodigoUnico",
                table: "Asesores");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Clientes",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Asesores",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_CodigoUnico",
                table: "Clientes",
                column: "CodigoUnico",
                unique: true,
                filter: "[Activo] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Asesores_CodigoUnico",
                table: "Asesores",
                column: "CodigoUnico",
                unique: true,
                filter: "[Activo] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clientes_CodigoUnico",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Asesores_CodigoUnico",
                table: "Asesores");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Asesores");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_CodigoUnico",
                table: "Clientes",
                column: "CodigoUnico",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Asesores_CodigoUnico",
                table: "Asesores",
                column: "CodigoUnico",
                unique: true);
        }
    }
}
