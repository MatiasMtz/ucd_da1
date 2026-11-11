using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UCD.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class Prestamos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Prestamos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SolicitanteId = table.Column<int>(type: "int", nullable: false),
                    TipoEquipamientoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaEsperadaDevolucion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ResolutorId = table.Column<int>(type: "int", nullable: true),
                    MotivoRechazo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prestamos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prestamos_TipoEquipamiento_TipoEquipamientoId",
                        column: x => x.TipoEquipamientoId,
                        principalTable: "TipoEquipamiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prestamos_Usuarios_ResolutorId",
                        column: x => x.ResolutorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prestamos_Usuarios_SolicitanteId",
                        column: x => x.SolicitanteId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrestamoUnidadFisica",
                columns: table => new
                {
                    PrestamoId = table.Column<int>(type: "int", nullable: false),
                    UnidadesAsignadasId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrestamoUnidadFisica", x => new { x.PrestamoId, x.UnidadesAsignadasId });
                    table.ForeignKey(
                        name: "FK_PrestamoUnidadFisica_Prestamos_PrestamoId",
                        column: x => x.PrestamoId,
                        principalTable: "Prestamos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PrestamoUnidadFisica_UnidadFisica_UnidadesAsignadasId",
                        column: x => x.UnidadesAsignadasId,
                        principalTable: "UnidadFisica",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_ResolutorId",
                table: "Prestamos",
                column: "ResolutorId");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_SolicitanteId",
                table: "Prestamos",
                column: "SolicitanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_TipoEquipamientoId",
                table: "Prestamos",
                column: "TipoEquipamientoId");

            migrationBuilder.CreateIndex(
                name: "IX_PrestamoUnidadFisica_UnidadesAsignadasId",
                table: "PrestamoUnidadFisica",
                column: "UnidadesAsignadasId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrestamoUnidadFisica");

            migrationBuilder.DropTable(
                name: "Prestamos");
        }
    }
}
