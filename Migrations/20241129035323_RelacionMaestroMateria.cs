using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColegioCrud.Migrations
{
    /// <inheritdoc />
    public partial class RelacionMaestroMateria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MateriaID",
                table: "Profesor",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MateriaID",
                table: "Profesor");
        }
    }
}
