using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UCD.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class Devoluciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Devoluciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrestamoId = table.Column<int>(type: "int", nullable: false),
                    RegistradorId = table.Column<int>(type: "int", nullable: false),
                    FechaHora = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devoluciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Devoluciones_Prestamos_PrestamoId",
                        column: x => x.PrestamoId,
                        principalTable: "Prestamos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Devoluciones_Usuarios_RegistradorId",
                        column: x => x.RegistradorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetalleDevolucion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UnidadId = table.Column<int>(type: "int", nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DevolucionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetalleDevolucion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetalleDevolucion_Devoluciones_DevolucionId",
                        column: x => x.DevolucionId,
                        principalTable: "Devoluciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetalleDevolucion_UnidadFisica_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "UnidadFisica",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CondicionDevolucion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DetalleDevolucionId = table.Column<int>(type: "int", nullable: true),
                    Tipo = table.Column<string>(type: "nvarchar(34)", maxLength: 34, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CondicionDevolucion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CondicionDevolucion_DetalleDevolucion_DetalleDevolucionId",
                        column: x => x.DetalleDevolucionId,
                        principalTable: "DetalleDevolucion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CondicionDevolucion_DetalleDevolucionId",
                table: "CondicionDevolucion",
                column: "DetalleDevolucionId",
                unique: true,
                filter: "[DetalleDevolucionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleDevolucion_DevolucionId",
                table: "DetalleDevolucion",
                column: "DevolucionId");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleDevolucion_UnidadId",
                table: "DetalleDevolucion",
                column: "UnidadId");

            migrationBuilder.CreateIndex(
                name: "IX_Devoluciones_PrestamoId",
                table: "Devoluciones",
                column: "PrestamoId");

            migrationBuilder.CreateIndex(
                name: "IX_Devoluciones_RegistradorId",
                table: "Devoluciones",
                column: "RegistradorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CondicionDevolucion");

            migrationBuilder.DropTable(
                name: "DetalleDevolucion");

            migrationBuilder.DropTable(
                name: "Devoluciones");
        }
    }
}
