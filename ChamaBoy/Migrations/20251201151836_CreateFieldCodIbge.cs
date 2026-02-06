using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChamaBoy.Migrations
{
    /// <inheritdoc />
    public partial class CreateFieldCodIbge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CodIbge",
                table: "Trampos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodIbge",
                table: "Trampos");
        }
    }
}
