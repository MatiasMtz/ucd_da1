using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UCD.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class TablaCatalogos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TipoEquipamiento_Catalogo_CatalogoId",
                table: "TipoEquipamiento");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Catalogo",
                table: "Catalogo");

            migrationBuilder.RenameTable(
                name: "Catalogo",
                newName: "Catalogos");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Catalogos",
                table: "Catalogos",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TipoEquipamiento_Catalogos_CatalogoId",
                table: "TipoEquipamiento",
                column: "CatalogoId",
                principalTable: "Catalogos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TipoEquipamiento_Catalogos_CatalogoId",
                table: "TipoEquipamiento");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Catalogos",
                table: "Catalogos");

            migrationBuilder.RenameTable(
                name: "Catalogos",
                newName: "Catalogo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Catalogo",
                table: "Catalogo",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TipoEquipamiento_Catalogo_CatalogoId",
                table: "TipoEquipamiento",
                column: "CatalogoId",
                principalTable: "Catalogo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
