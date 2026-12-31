using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionComercial.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261231185058_SemillaProveedorVarios : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Proveedores",
            columns: new[] { "Id", "Activo", "Cuit", "NegocioId", "Nombre", "Telefono" },
            values: new object[] { 1, true, null, 1, "Varios", null });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Proveedores",
            keyColumn: "Id",
            keyValue: 1);
    }
}
