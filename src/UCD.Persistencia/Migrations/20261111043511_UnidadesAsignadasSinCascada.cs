using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UCD.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class UnidadesAsignadasSinCascada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrestamoUnidadFisica_Prestamos_PrestamoId",
                table: "PrestamoUnidadFisica");

            migrationBuilder.DropForeignKey(
                name: "FK_PrestamoUnidadFisica_UnidadFisica_UnidadesAsignadasId",
                table: "PrestamoUnidadFisica");

            migrationBuilder.AddForeignKey(
                name: "FK_PrestamoUnidadFisica_Prestamos_PrestamoId",
                table: "PrestamoUnidadFisica",
                column: "PrestamoId",
                principalTable: "Prestamos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PrestamoUnidadFisica_UnidadFisica_UnidadesAsignadasId",
                table: "PrestamoUnidadFisica",
                column: "UnidadesAsignadasId",
                principalTable: "UnidadFisica",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrestamoUnidadFisica_Prestamos_PrestamoId",
                table: "PrestamoUnidadFisica");

            migrationBuilder.DropForeignKey(
                name: "FK_PrestamoUnidadFisica_UnidadFisica_UnidadesAsignadasId",
                table: "PrestamoUnidadFisica");

            migrationBuilder.AddForeignKey(
                name: "FK_PrestamoUnidadFisica_Prestamos_PrestamoId",
                table: "PrestamoUnidadFisica",
                column: "PrestamoId",
                principalTable: "Prestamos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PrestamoUnidadFisica_UnidadFisica_UnidadesAsignadasId",
                table: "PrestamoUnidadFisica",
                column: "UnidadesAsignadasId",
                principalTable: "UnidadFisica",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
