using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionAlmacenDLola.Migrations
{
    /// <inheritdoc />
    public partial class ControlCalidad : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EstadoCalidad",
                table: "DetallesIngreso",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Bueno");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaVencimiento",
                table: "DetallesIngreso",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstadoCalidad",
                table: "DetallesIngreso");

            migrationBuilder.DropColumn(
                name: "FechaVencimiento",
                table: "DetallesIngreso");
        }
    }
}
