using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColegioCrud.Migrations
{
    /// <inheritdoc />
    public partial class RelacionMaestroMateria2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Materias_Profesor_ProfesorID",
                table: "Materias");

            migrationBuilder.DropIndex(
                name: "IX_Materias_ProfesorID",
                table: "Materias");

            migrationBuilder.DropColumn(
                name: "MateriaID",
                table: "Profesor");

            migrationBuilder.DropColumn(
                name: "ProfesorID",
                table: "Materias");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MateriaID",
                table: "Profesor",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProfesorID",
                table: "Materias",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Materias_ProfesorID",
                table: "Materias",
                column: "ProfesorID");

            migrationBuilder.AddForeignKey(
                name: "FK_Materias_Profesor_ProfesorID",
                table: "Materias",
                column: "ProfesorID",
                principalTable: "Profesor",
                principalColumn: "ID");
        }
    }
}
