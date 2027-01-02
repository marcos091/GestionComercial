using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionComercial.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20270102003058_IndiceUnicoComprobante : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_IngresosMercaderia_NegocioId",
            table: "IngresosMercaderia");

        migrationBuilder.Sql("""
            UPDATE "IngresosMercaderia"
            SET "NumeroComprobante" = NULLIF(UPPER(BTRIM("NumeroComprobante")), '')
            WHERE "NumeroComprobante" IS NOT NULL;
            """);    

        migrationBuilder.CreateIndex(
            name: "IX_IngresosMercaderia_NegocioId_ProveedorId_NumeroComprobante",
            table: "IngresosMercaderia",
            columns: new[] { "NegocioId", "ProveedorId", "NumeroComprobante" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_IngresosMercaderia_NegocioId_ProveedorId_NumeroComprobante",
            table: "IngresosMercaderia");

        migrationBuilder.CreateIndex(
            name: "IX_IngresosMercaderia_NegocioId",
            table: "IngresosMercaderia",
            column: "NegocioId");
    }
}
