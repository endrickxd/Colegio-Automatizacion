using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColegioCrud.Migrations
{
    /// <inheritdoc />
    public partial class CalificacionesModelo4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Calificaciones_Materias_MateriaID1",
                table: "Calificaciones");

            migrationBuilder.DropIndex(
                name: "IX_Calificaciones_MateriaID1",
                table: "Calificaciones");

            migrationBuilder.DropColumn(
                name: "MateriaID1",
                table: "Calificaciones");

            migrationBuilder.AlterColumn<int>(
                name: "MateriaID",
                table: "Calificaciones",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Calificaciones_MateriaID",
                table: "Calificaciones",
                column: "MateriaID");

            migrationBuilder.AddForeignKey(
                name: "FK_Calificaciones_Materias_MateriaID",
                table: "Calificaciones",
                column: "MateriaID",
                principalTable: "Materias",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Calificaciones_Materias_MateriaID",
                table: "Calificaciones");

            migrationBuilder.DropIndex(
                name: "IX_Calificaciones_MateriaID",
                table: "Calificaciones");

            migrationBuilder.AlterColumn<string>(
                name: "MateriaID",
                table: "Calificaciones",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "MateriaID1",
                table: "Calificaciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Calificaciones_MateriaID1",
                table: "Calificaciones",
                column: "MateriaID1");

            migrationBuilder.AddForeignKey(
                name: "FK_Calificaciones_Materias_MateriaID1",
                table: "Calificaciones",
                column: "MateriaID1",
                principalTable: "Materias",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
