using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChamaBoy.Migrations
{
    /// <inheritdoc />
    public partial class CreateFieldsPrecisaBagPrecisaInternet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "PrecisaBag",
                table: "Trampos",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PrecisaInternet",
                table: "Trampos",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrecisaBag",
                table: "Trampos");

            migrationBuilder.DropColumn(
                name: "PrecisaInternet",
                table: "Trampos");
        }
    }
}
