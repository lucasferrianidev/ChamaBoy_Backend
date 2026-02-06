using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChamaBoy.Migrations
{
    /// <inheritdoc />
    public partial class CreateFieldJantaInclusa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Janta",
                table: "Trampos",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "JantaInclusa",
                table: "Trampos",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "JantaInclusa",
                table: "Trampos");

            migrationBuilder.UpdateData(
                table: "Trampos",
                keyColumn: "Janta",
                keyValue: null,
                column: "Janta",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Janta",
                table: "Trampos",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
