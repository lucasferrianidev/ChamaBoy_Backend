using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChamaBoy.Migrations
{
    /// <inheritdoc />
    public partial class CreatedFieldCriadoEmInTrampo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CriadoEm",
                table: "Trampos",
                type: "datetime(6)",
                nullable: false,
                defaultValueSql: "(UTC_TIMESTAMP())");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CriadoEm",
                table: "Trampos");
        }
    }
}
