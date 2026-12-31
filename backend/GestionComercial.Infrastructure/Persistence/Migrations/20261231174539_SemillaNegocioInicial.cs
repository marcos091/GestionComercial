using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionComercial.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261231174539_SemillaNegocioInicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Negocios",
            columns: new[] { "Id", "Activo", "FechaAlta", "Nombre", "Rubro" },
            values: new object[] { 1, true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sandwichería", "Sandwichería" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Negocios",
            keyColumn: "Id",
            keyValue: 1);
    }
}
