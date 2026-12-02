using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColegioCrud.Migrations
{
    /// <inheritdoc />
    public partial class CreateProfesorMateriaRelationship : Migration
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
                name: "ProfesorID",
                table: "Materias");

            migrationBuilder.CreateTable(
                name: "ProfesorMaterias",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProfesorID = table.Column<int>(type: "int", nullable: false),
                    MateriaID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfesorMaterias", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ProfesorMaterias_Materias_MateriaID",
                        column: x => x.MateriaID,
                        principalTable: "Materias",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProfesorMaterias_Profesor_ProfesorID",
                        column: x => x.ProfesorID,
                        principalTable: "Profesor",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProfesorMaterias_MateriaID",
                table: "ProfesorMaterias",
                column: "MateriaID");

            migrationBuilder.CreateIndex(
                name: "IX_ProfesorMaterias_ProfesorID",
                table: "ProfesorMaterias",
                column: "ProfesorID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProfesorMaterias");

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
