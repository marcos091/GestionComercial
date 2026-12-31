using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GestionComercial.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261231170425_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Negocios",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Rubro = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Activo = table.Column<bool>(type: "boolean", nullable: false),
                FechaAlta = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Negocios", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Categorias",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Activo = table.Column<bool>(type: "boolean", nullable: false),
                NegocioId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categorias", x => x.Id);
                table.ForeignKey(
                    name: "FK_Categorias_Negocios_NegocioId",
                    column: x => x.NegocioId,
                    principalTable: "Negocios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MovimientosCaja",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Monto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Concepto = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                NegocioId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MovimientosCaja", x => x.Id);
                table.ForeignKey(
                    name: "FK_MovimientosCaja_Negocios_NegocioId",
                    column: x => x.NegocioId,
                    principalTable: "Negocios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Pedidos",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Numero = table.Column<int>(type: "integer", nullable: false),
                Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Estado = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                MedioPago = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Observaciones = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                NegocioId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Pedidos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Pedidos_Negocios_NegocioId",
                    column: x => x.NegocioId,
                    principalTable: "Negocios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Proveedores",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Telefono = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                Cuit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                Activo = table.Column<bool>(type: "boolean", nullable: false),
                NegocioId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Proveedores", x => x.Id);
                table.ForeignKey(
                    name: "FK_Proveedores_Negocios_NegocioId",
                    column: x => x.NegocioId,
                    principalTable: "Negocios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Usuarios",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                PasswordHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                Rol = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Activo = table.Column<bool>(type: "boolean", nullable: false),
                NegocioId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Usuarios", x => x.Id);
                table.ForeignKey(
                    name: "FK_Usuarios_Negocios_NegocioId",
                    column: x => x.NegocioId,
                    principalTable: "Negocios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Productos",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                CategoriaId = table.Column<int>(type: "integer", nullable: true),
                Precio = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                StockActual = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                StockMinimo = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                UnidadMedida = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Activo = table.Column<bool>(type: "boolean", nullable: false),
                NegocioId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Productos", x => x.Id);
                table.ForeignKey(
                    name: "FK_Productos_Categorias_CategoriaId",
                    column: x => x.CategoriaId,
                    principalTable: "Categorias",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Productos_Negocios_NegocioId",
                    column: x => x.NegocioId,
                    principalTable: "Negocios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "IngresosMercaderia",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ProveedorId = table.Column<int>(type: "integer", nullable: false),
                NumeroComprobante = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                Total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                NegocioId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_IngresosMercaderia", x => x.Id);
                table.ForeignKey(
                    name: "FK_IngresosMercaderia_Negocios_NegocioId",
                    column: x => x.NegocioId,
                    principalTable: "Negocios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_IngresosMercaderia_Proveedores_ProveedorId",
                    column: x => x.ProveedorId,
                    principalTable: "Proveedores",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "DetallesPedido",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PedidoId = table.Column<int>(type: "integer", nullable: false),
                ProductoId = table.Column<int>(type: "integer", nullable: false),
                Cantidad = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                PrecioUnitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DetallesPedido", x => x.Id);
                table.ForeignKey(
                    name: "FK_DetallesPedido_Pedidos_PedidoId",
                    column: x => x.PedidoId,
                    principalTable: "Pedidos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_DetallesPedido_Productos_ProductoId",
                    column: x => x.ProductoId,
                    principalTable: "Productos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "DetallesIngreso",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                IngresoMercaderiaId = table.Column<int>(type: "integer", nullable: false),
                ProductoId = table.Column<int>(type: "integer", nullable: false),
                Cantidad = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                CostoUnitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DetallesIngreso", x => x.Id);
                table.ForeignKey(
                    name: "FK_DetallesIngreso_IngresosMercaderia_IngresoMercaderiaId",
                    column: x => x.IngresoMercaderiaId,
                    principalTable: "IngresosMercaderia",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_DetallesIngreso_Productos_ProductoId",
                    column: x => x.ProductoId,
                    principalTable: "Productos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "MovimientosStock",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ProductoId = table.Column<int>(type: "integer", nullable: false),
                Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                Tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Cantidad = table.Column<decimal>(type: "numeric(18,3)", precision: 18, scale: 3, nullable: false),
                PedidoId = table.Column<int>(type: "integer", nullable: true),
                IngresoMercaderiaId = table.Column<int>(type: "integer", nullable: true),
                Motivo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                NegocioId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MovimientosStock", x => x.Id);
                table.ForeignKey(
                    name: "FK_MovimientosStock_IngresosMercaderia_IngresoMercaderiaId",
                    column: x => x.IngresoMercaderiaId,
                    principalTable: "IngresosMercaderia",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MovimientosStock_Negocios_NegocioId",
                    column: x => x.NegocioId,
                    principalTable: "Negocios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MovimientosStock_Pedidos_PedidoId",
                    column: x => x.PedidoId,
                    principalTable: "Pedidos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MovimientosStock_Productos_ProductoId",
                    column: x => x.ProductoId,
                    principalTable: "Productos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Categorias_NegocioId",
            table: "Categorias",
            column: "NegocioId");

        migrationBuilder.CreateIndex(
            name: "IX_DetallesIngreso_IngresoMercaderiaId",
            table: "DetallesIngreso",
            column: "IngresoMercaderiaId");

        migrationBuilder.CreateIndex(
            name: "IX_DetallesIngreso_ProductoId",
            table: "DetallesIngreso",
            column: "ProductoId");

        migrationBuilder.CreateIndex(
            name: "IX_DetallesPedido_PedidoId",
            table: "DetallesPedido",
            column: "PedidoId");

        migrationBuilder.CreateIndex(
            name: "IX_DetallesPedido_ProductoId",
            table: "DetallesPedido",
            column: "ProductoId");

        migrationBuilder.CreateIndex(
            name: "IX_IngresosMercaderia_NegocioId",
            table: "IngresosMercaderia",
            column: "NegocioId");

        migrationBuilder.CreateIndex(
            name: "IX_IngresosMercaderia_ProveedorId",
            table: "IngresosMercaderia",
            column: "ProveedorId");

        migrationBuilder.CreateIndex(
            name: "IX_MovimientosCaja_NegocioId",
            table: "MovimientosCaja",
            column: "NegocioId");

        migrationBuilder.CreateIndex(
            name: "IX_MovimientosStock_IngresoMercaderiaId",
            table: "MovimientosStock",
            column: "IngresoMercaderiaId");

        migrationBuilder.CreateIndex(
            name: "IX_MovimientosStock_NegocioId",
            table: "MovimientosStock",
            column: "NegocioId");

        migrationBuilder.CreateIndex(
            name: "IX_MovimientosStock_PedidoId",
            table: "MovimientosStock",
            column: "PedidoId");

        migrationBuilder.CreateIndex(
            name: "IX_MovimientosStock_ProductoId",
            table: "MovimientosStock",
            column: "ProductoId");

        migrationBuilder.CreateIndex(
            name: "IX_Pedidos_NegocioId_Numero",
            table: "Pedidos",
            columns: new[] { "NegocioId", "Numero" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Productos_CategoriaId",
            table: "Productos",
            column: "CategoriaId");

        migrationBuilder.CreateIndex(
            name: "IX_Productos_NegocioId",
            table: "Productos",
            column: "NegocioId");

        migrationBuilder.CreateIndex(
            name: "IX_Proveedores_NegocioId",
            table: "Proveedores",
            column: "NegocioId");

        migrationBuilder.CreateIndex(
            name: "IX_Usuarios_Email",
            table: "Usuarios",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Usuarios_NegocioId",
            table: "Usuarios",
            column: "NegocioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DetallesIngreso");

        migrationBuilder.DropTable(
            name: "DetallesPedido");

        migrationBuilder.DropTable(
            name: "MovimientosCaja");

        migrationBuilder.DropTable(
            name: "MovimientosStock");

        migrationBuilder.DropTable(
            name: "Usuarios");

        migrationBuilder.DropTable(
            name: "IngresosMercaderia");

        migrationBuilder.DropTable(
            name: "Pedidos");

        migrationBuilder.DropTable(
            name: "Productos");

        migrationBuilder.DropTable(
            name: "Proveedores");

        migrationBuilder.DropTable(
            name: "Categorias");

        migrationBuilder.DropTable(
            name: "Negocios");
    }
}
