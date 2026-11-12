using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UCD.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class Movimientos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Movimientos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaHora = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ResolutorId = table.Column<int>(type: "int", nullable: true),
                    PrestamoId = table.Column<int>(type: "int", nullable: false),
                    UnidadId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movimientos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Movimientos_Prestamos_PrestamoId",
                        column: x => x.PrestamoId,
                        principalTable: "Prestamos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Movimientos_UnidadFisica_UnidadId",
                        column: x => x.UnidadId,
                        principalTable: "UnidadFisica",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Movimientos_Usuarios_ResolutorId",
                        column: x => x.ResolutorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_PrestamoId",
                table: "Movimientos",
                column: "PrestamoId");

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_ResolutorId",
                table: "Movimientos",
                column: "ResolutorId");

            migrationBuilder.CreateIndex(
                name: "IX_Movimientos_UnidadId",
                table: "Movimientos",
                column: "UnidadId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Movimientos");
        }
    }
}
