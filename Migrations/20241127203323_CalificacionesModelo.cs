using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ColegioCrud.Migrations
{
    /// <inheritdoc />
    public partial class CalificacionesModelo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Literal",
                table: "Calificaciones");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Literal",
                table: "Calificaciones",
                type: "nvarchar(1)",
                nullable: false,
                defaultValue: "");
        }
    }
}
