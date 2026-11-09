using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UCD.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class CatalogoTiposYUnidades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Catalogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    EstaEliminado = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Catalogo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoEquipamiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DuracionMaximaDias = table.Column<int>(type: "int", nullable: false),
                    AprobacionPrevia = table.Column<bool>(type: "bit", nullable: false),
                    Categoria = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    CatalogoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoEquipamiento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TipoEquipamiento_Catalogo_CatalogoId",
                        column: x => x.CatalogoId,
                        principalTable: "Catalogo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UnidadFisica",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Identificacion = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Ubicacion = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    NumeroSerie = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    TipoEquipamientoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnidadFisica", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnidadFisica_TipoEquipamiento_TipoEquipamientoId",
                        column: x => x.TipoEquipamientoId,
                        principalTable: "TipoEquipamiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TipoEquipamiento_CatalogoId",
                table: "TipoEquipamiento",
                column: "CatalogoId");

            migrationBuilder.CreateIndex(
                name: "IX_UnidadFisica_Identificacion",
                table: "UnidadFisica",
                column: "Identificacion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UnidadFisica_NumeroSerie",
                table: "UnidadFisica",
                column: "NumeroSerie",
                unique: true,
                filter: "[NumeroSerie] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UnidadFisica_TipoEquipamientoId",
                table: "UnidadFisica",
                column: "TipoEquipamientoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UnidadFisica");

            migrationBuilder.DropTable(
                name: "TipoEquipamiento");

            migrationBuilder.DropTable(
                name: "Catalogo");
        }
    }
}
