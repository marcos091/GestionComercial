using GestionComercial.Application.Common.Exceptions;
using GestionComercial.Application.IngresosMercaderia;
using GestionComercial.Application.IngresosMercaderia.Dtos;
using GestionComercial.Application.Tests.Common;
using GestionComercial.Domain.Entities;
using GestionComercial.Domain.Enums;
using GestionComercial.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestionComercial.Application.Tests.IngresosMercaderia;

/// <summary>
/// Pruebas unitarias de reglas de negocio para <see cref="IngresoMercaderiaService"/>.
/// </summary>
public class IngresoMercaderiaServiceTests
{
    private const int NegocioPrincipalId = 1;
    private const int OtroNegocioId = 2;

    [Fact]
    public async Task RegistrarAsync_IngresoValido_SumaStockDeCadaProducto()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var pan = await SembrarProductoAsync(context, NegocioPrincipalId, "Pan", stockInicial: 5m);
        var queso = await SembrarProductoAsync(context, NegocioPrincipalId, "Queso", stockInicial: 1.5m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        await servicio.RegistrarAsync(new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: null,
            Detalles:
            [
                new CrearDetalleIngresoDto(pan.Id, Cantidad: 10m, CostoUnitario: 150m),
                new CrearDetalleIngresoDto(queso.Id, Cantidad: 2.5m, CostoUnitario: 400m)
            ]));

        var panEnDb = await context.Productos.AsNoTracking().SingleAsync(p => p.Id == pan.Id);
        var quesoEnDb = await context.Productos.AsNoTracking().SingleAsync(p => p.Id == queso.Id);

        Assert.Equal(15m, panEnDb.StockActual);
        Assert.Equal(4m, quesoEnDb.StockActual);
    }

    [Fact]
    public async Task RegistrarAsync_IngresoValido_CreaMovimientoDeEntradaPorLinea()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var pan = await SembrarProductoAsync(context, NegocioPrincipalId, "Pan", stockInicial: 0m);
        var queso = await SembrarProductoAsync(context, NegocioPrincipalId, "Queso", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var resultado = await servicio.RegistrarAsync(new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: "B-0010",
            Detalles:
            [
                new CrearDetalleIngresoDto(pan.Id, Cantidad: 10m, CostoUnitario: 150m),
                new CrearDetalleIngresoDto(queso.Id, Cantidad: 2.5m, CostoUnitario: 400m)
            ]));

        var movimientos = await context.MovimientosStock.AsNoTracking().ToListAsync();

        Assert.Equal(2, movimientos.Count);

        var movimientoPan = Assert.Single(movimientos, m => m.ProductoId == pan.Id);
        var movimientoQueso = Assert.Single(movimientos, m => m.ProductoId == queso.Id);

        Assert.Equal(10m, movimientoPan.Cantidad);
        Assert.Equal(2.5m, movimientoQueso.Cantidad);

        Assert.All(movimientos, m =>
        {
            Assert.Equal(TipoMovimientoStock.Entrada, m.Tipo);
            Assert.Equal(resultado.Id, m.IngresoMercaderiaId);
            Assert.Equal(NegocioPrincipalId, m.NegocioId);
            Assert.Equal("Ingreso de mercadería", m.Motivo);
            Assert.Null(m.PedidoId);
        });
    }

    [Fact]
    public async Task RegistrarAsync_IngresoValido_CalculaTotalEnElServidor()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var pan = await SembrarProductoAsync(context, NegocioPrincipalId, "Pan", stockInicial: 0m);
        var queso = await SembrarProductoAsync(context, NegocioPrincipalId, "Queso", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        // 10 x 150 = 1500 y 2.5 x 400 = 1000, total 2500.
        var resultado = await servicio.RegistrarAsync(new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: null,
            Detalles:
            [
                new CrearDetalleIngresoDto(pan.Id, Cantidad: 10m, CostoUnitario: 150m),
                new CrearDetalleIngresoDto(queso.Id, Cantidad: 2.5m, CostoUnitario: 400m)
            ]));

        var ingresoEnDb = await context.IngresosMercaderia
            .AsNoTracking()
            .SingleAsync(i => i.Id == resultado.Id);

        Assert.Equal(2500m, resultado.Total);
        Assert.Equal(2500m, ingresoEnDb.Total);
        Assert.Equal(NegocioPrincipalId, ingresoEnDb.NegocioId);

        Assert.Equal(2, resultado.Detalles.Count);
        Assert.Equal(1500m, Assert.Single(resultado.Detalles, d => d.ProductoId == pan.Id).Subtotal);
        Assert.Equal(1000m, Assert.Single(resultado.Detalles, d => d.ProductoId == queso.Id).Subtotal);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RegistrarAsync_SinDetalles_LanzaValidacionException(bool detallesNulos)
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var detalles = detallesNulos ? null! : new List<CrearDetalleIngresoDto>();
        var dto = new CrearIngresoDto(proveedor.Id, NumeroComprobante: null, Detalles: detalles);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.RegistrarAsync(dto));
    }

    [Fact]
    public async Task RegistrarAsync_ProductoRepetido_LanzaValidacionException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var pan = await SembrarProductoAsync(context, NegocioPrincipalId, "Pan", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var dto = new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: null,
            Detalles:
            [
                new CrearDetalleIngresoDto(pan.Id, Cantidad: 1m, CostoUnitario: 100m),
                new CrearDetalleIngresoDto(pan.Id, Cantidad: 2m, CostoUnitario: 100m)
            ]);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.RegistrarAsync(dto));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task RegistrarAsync_CantidadCeroONegativa_LanzaValidacionException(int cantidad)
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var pan = await SembrarProductoAsync(context, NegocioPrincipalId, "Pan", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var dto = new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: null,
            Detalles: [new CrearDetalleIngresoDto(pan.Id, Cantidad: cantidad, CostoUnitario: 100m)]);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.RegistrarAsync(dto));
    }

    [Fact]
    public async Task RegistrarAsync_ProveedorDeOtroNegocio_LanzaValidacionException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedorAjeno = await SembrarProveedorAsync(context, OtroNegocioId);
        var pan = await SembrarProductoAsync(context, NegocioPrincipalId, "Pan", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var dto = new CrearIngresoDto(
            ProveedorId: proveedorAjeno.Id,
            NumeroComprobante: null,
            Detalles: [new CrearDetalleIngresoDto(pan.Id, Cantidad: 1m, CostoUnitario: 100m)]);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.RegistrarAsync(dto));
    }

    [Fact]
    public async Task RegistrarAsync_ProductoInactivo_LanzaValidacionException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var inactivo = await SembrarProductoAsync(context, NegocioPrincipalId, "Jamón discontinuado", stockInicial: 0m, activo: false);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var dto = new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: null,
            Detalles: [new CrearDetalleIngresoDto(inactivo.Id, Cantidad: 1m, CostoUnitario: 100m)]);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.RegistrarAsync(dto));
    }

    [Fact]
    public async Task RegistrarAsync_ComprobanteEnMinusculasYConEspacios_SeGuardaNormalizadoEnMayusculas()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var pan = await SembrarProductoAsync(context, NegocioPrincipalId, "Pan", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var resultado = await servicio.RegistrarAsync(new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: "  fa-0012-b  ",
            Detalles: [new CrearDetalleIngresoDto(pan.Id, Cantidad: 1m, CostoUnitario: 100m)]));

        var ingresoEnDb = await context.IngresosMercaderia
            .AsNoTracking()
            .SingleAsync(i => i.Id == resultado.Id);

        Assert.Equal("FA-0012-B", resultado.NumeroComprobante);
        Assert.Equal("FA-0012-B", ingresoEnDb.NumeroComprobante);
    }

    // Nota: la captura de DbUpdateException por violación del índice único en PostgreSQL (código 23505)
    // ante dos registros simultáneos se verifica contra la base PostgreSQL real, ya que el proveedor
    // EF Core InMemory no aplica índices únicos ni emite PostgresException.
    [Theory]
    [InlineData("A-0001", " a-0001 ")]
    [InlineData("fac-0001", "FAC-0001")]
    [InlineData("Fac-0001", "fAc-0001")]
    public async Task RegistrarAsync_ComprobanteRepetidoMismoProveedor_LanzaValidacionException(
        string primerComprobante,
        string segundoComprobante)
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var pan = await SembrarProductoAsync(context, NegocioPrincipalId, "Pan", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        await servicio.RegistrarAsync(new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: primerComprobante,
            Detalles: [new CrearDetalleIngresoDto(pan.Id, Cantidad: 1m, CostoUnitario: 100m)]));

        // Mismo comprobante con distinta capitalización y/o espacios: debe detectarse como repetido.
        var repetido = new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: segundoComprobante,
            Detalles: [new CrearDetalleIngresoDto(pan.Id, Cantidad: 2m, CostoUnitario: 100m)]);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.RegistrarAsync(repetido));
    }

    [Fact]
    public async Task RegistrarAsync_DosIngresosSinComprobanteMismoProveedor_SePermitenAmbos()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var pan = await SembrarProductoAsync(context, NegocioPrincipalId, "Pan", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var primero = await servicio.RegistrarAsync(new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: null,
            Detalles: [new CrearDetalleIngresoDto(pan.Id, Cantidad: 1m, CostoUnitario: 100m)]));

        var segundo = await servicio.RegistrarAsync(new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: "   ",
            Detalles: [new CrearDetalleIngresoDto(pan.Id, Cantidad: 2m, CostoUnitario: 100m)]));

        Assert.Null(primero.NumeroComprobante);
        Assert.Null(segundo.NumeroComprobante);
        Assert.Equal(2, await context.IngresosMercaderia.AsNoTracking().CountAsync());
    }

    [Fact]
    public async Task RegistrarAsync_Invalido_NoModificaStock()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var pan = await SembrarProductoAsync(context, NegocioPrincipalId, "Pan", stockInicial: 7m);
        var inactivo = await SembrarProductoAsync(context, NegocioPrincipalId, "Jamón discontinuado", stockInicial: 3m, activo: false);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        // Una línea válida y otra con un producto inactivo: no se debe aplicar ninguna.
        var dto = new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: "C-0001",
            Detalles:
            [
                new CrearDetalleIngresoDto(pan.Id, Cantidad: 10m, CostoUnitario: 150m),
                new CrearDetalleIngresoDto(inactivo.Id, Cantidad: 2m, CostoUnitario: 400m)
            ]);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.RegistrarAsync(dto));

        var panEnDb = await context.Productos.AsNoTracking().SingleAsync(p => p.Id == pan.Id);
        var inactivoEnDb = await context.Productos.AsNoTracking().SingleAsync(p => p.Id == inactivo.Id);

        Assert.Equal(7m, panEnDb.StockActual);
        Assert.Equal(3m, inactivoEnDb.StockActual);
        Assert.Equal(0, await context.IngresosMercaderia.AsNoTracking().CountAsync());
        Assert.Equal(0, await context.DetallesIngreso.AsNoTracking().CountAsync());
        Assert.Equal(0, await context.MovimientosStock.AsNoTracking().CountAsync());
    }

    [Fact]
    public async Task ObtenerPorIdAsync_IngresoDeOtroNegocio_LanzaNoEncontradoException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedorAjeno = await SembrarProveedorAsync(context, OtroNegocioId);
        var productoAjeno = await SembrarProductoAsync(context, OtroNegocioId, "Producto ajeno", stockInicial: 0m);

        var ingresoAjeno = new IngresoMercaderia
        {
            NegocioId = OtroNegocioId,
            ProveedorId = proveedorAjeno.Id,
            Fecha = DateTime.UtcNow,
            NumeroComprobante = "X-0001",
            Total = 100m,
            Detalles =
            {
                new DetalleIngreso
                {
                    ProductoId = productoAjeno.Id,
                    Cantidad = 1m,
                    CostoUnitario = 100m
                }
            }
        };
        context.IngresosMercaderia.Add(ingresoAjeno);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        await Assert.ThrowsAsync<NoEncontradoException>(() => servicio.ObtenerPorIdAsync(ingresoAjeno.Id));
    }

    [Fact]
    public async Task RegistrarAsync_CantidadConMasDeTresDecimales_LanzaValidacionException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var producto = await SembrarProductoAsync(context, NegocioPrincipalId, "Harina", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var dto = new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: null,
            Detalles: [new CrearDetalleIngresoDto(producto.Id, Cantidad: 1.1234m, CostoUnitario: 100m)]);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.RegistrarAsync(dto));
    }

    [Fact]
    public async Task RegistrarAsync_CostoUnitarioConMasDeDosDecimales_LanzaValidacionException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var producto = await SembrarProductoAsync(context, NegocioPrincipalId, "Harina", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var dto = new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: null,
            Detalles: [new CrearDetalleIngresoDto(producto.Id, Cantidad: 1m, CostoUnitario: 10.555m)]);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.RegistrarAsync(dto));
    }

    [Fact]
    public async Task RegistrarAsync_CostoUnitarioNegativo_LanzaValidacionException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var producto = await SembrarProductoAsync(context, NegocioPrincipalId, "Harina", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var dto = new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: null,
            Detalles: [new CrearDetalleIngresoDto(producto.Id, Cantidad: 1m, CostoUnitario: -0.01m)]);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.RegistrarAsync(dto));
    }

    [Fact]
    public async Task RegistrarAsync_ProveedorInactivo_LanzaValidacionException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedorInactivo = await SembrarProveedorAsync(context, NegocioPrincipalId, activo: false);
        var producto = await SembrarProductoAsync(context, NegocioPrincipalId, "Harina", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var dto = new CrearIngresoDto(
            ProveedorId: proveedorInactivo.Id,
            NumeroComprobante: null,
            Detalles: [new CrearDetalleIngresoDto(producto.Id, Cantidad: 2m, CostoUnitario: 100m)]);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.RegistrarAsync(dto));
    }

    [Fact]
    public async Task RegistrarAsync_ComprobanteSuperaLongitudMaxima_LanzaValidacionException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);
        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var producto = await SembrarProductoAsync(context, NegocioPrincipalId, "Harina", stockInicial: 0m);
        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        // 51 caracteres significativos luego de Trim (el máximo permitido es 50).
        var comprobanteExcedido = $"  {new string('A', 51)}  ";
        var dto = new CrearIngresoDto(
            ProveedorId: proveedor.Id,
            NumeroComprobante: comprobanteExcedido,
            Detalles: [new CrearDetalleIngresoDto(producto.Id, Cantidad: 1m, CostoUnitario: 100m)]);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.RegistrarAsync(dto));
    }

    [Fact]
    public async Task ListarAsync_AislaPorNegocioYOrdenaPorFechaDescendente()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);

        var proveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var productoA = await SembrarProductoAsync(context, NegocioPrincipalId, "Harina", stockInicial: 0m);
        var productoB = await SembrarProductoAsync(context, NegocioPrincipalId, "Aceite", stockInicial: 0m);

        var proveedorAjeno = await SembrarProveedorAsync(context, OtroNegocioId);
        var productoAjeno = await SembrarProductoAsync(context, OtroNegocioId, "Producto ajeno", stockInicial: 0m);

        // Se insertan desordenados respecto de Fecha para comprobar que el orden no dependa del Id.
        var ingresoIntermedio = await SembrarIngresoAsync(
            context,
            NegocioPrincipalId,
            proveedor.Id,
            new DateTime(2026, 12, 15, 14, 0, 0, DateTimeKind.Utc),
            "A-0002",
            (productoA.Id, 3m, 100m));

        var ingresoAntiguo = await SembrarIngresoAsync(
            context,
            NegocioPrincipalId,
            proveedor.Id,
            new DateTime(2026, 12, 10, 9, 0, 0, DateTimeKind.Utc),
            "A-0001",
            (productoA.Id, 2m, 100m),
            (productoB.Id, 1m, 250m));

        var ingresoReciente = await SembrarIngresoAsync(
            context,
            NegocioPrincipalId,
            proveedor.Id,
            new DateTime(2026, 12, 20, 18, 30, 0, DateTimeKind.Utc),
            "A-0003",
            (productoA.Id, 5m, 100m),
            (productoB.Id, 4m, 250m));

        await SembrarIngresoAsync(
            context,
            OtroNegocioId,
            proveedorAjeno.Id,
            new DateTime(2026, 12, 21, 12, 0, 0, DateTimeKind.Utc),
            "X-0001",
            (productoAjeno.Id, 1m, 100m));

        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        var resultado = await servicio.ListarAsync();

        Assert.Equal(3, resultado.Count);
        Assert.Equal(
            [ingresoReciente.Id, ingresoIntermedio.Id, ingresoAntiguo.Id],
            resultado.Select(r => r.Id));

        Assert.Equal(2, resultado[0].CantidadItems);
        Assert.Equal(1, resultado[1].CantidadItems);
        Assert.Equal(2, resultado[2].CantidadItems);
        Assert.All(resultado, r => Assert.Equal(proveedor.Nombre, r.ProveedorNombre));
    }

    [Fact]
    public async Task ListarAsync_FiltraPorProveedorYRangoIncluyendoDiaCompletoEnHasta()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        await SembrarNegociosAsync(context);

        var proveedorBuscado = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var otroProveedor = await SembrarProveedorAsync(context, NegocioPrincipalId);
        var producto = await SembrarProductoAsync(context, NegocioPrincipalId, "Harina", stockInicial: 0m);

        // Antes de 'desde' (09:59 UTC del mismo día): debe quedar afuera.
        await SembrarIngresoAsync(
            context,
            NegocioPrincipalId,
            proveedorBuscado.Id,
            new DateTime(2026, 12, 31, 9, 59, 0, DateTimeKind.Utc),
            "F-0001",
            (producto.Id, 1m, 100m));

        // Justo en 'desde' (10:00 UTC): debe incluirse.
        var ingresoEnInicio = await SembrarIngresoAsync(
            context,
            NegocioPrincipalId,
            proveedorBuscado.Id,
            new DateTime(2026, 12, 31, 10, 0, 0, DateTimeKind.Utc),
            "F-0002",
            (producto.Id, 2m, 100m));

        // Cerca del final del día de 'hasta' (23:30 UTC): debe incluirse porque 'hasta' viene sin hora.
        var ingresoFinDelDia = await SembrarIngresoAsync(
            context,
            NegocioPrincipalId,
            proveedorBuscado.Id,
            new DateTime(2026, 12, 31, 23, 30, 0, DateTimeKind.Utc),
            "F-0003",
            (producto.Id, 3m, 100m));

        // Inicio del día siguiente (00:00 UTC): debe quedar afuera (límite superior exclusivo).
        await SembrarIngresoAsync(
            context,
            NegocioPrincipalId,
            proveedorBuscado.Id,
            new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            "F-0004",
            (producto.Id, 1m, 100m));

        // Dentro del rango horario pero de otro proveedor: debe quedar afuera.
        await SembrarIngresoAsync(
            context,
            NegocioPrincipalId,
            otroProveedor.Id,
            new DateTime(2026, 12, 31, 15, 0, 0, DateTimeKind.Utc),
            "OTRO-01",
            (producto.Id, 4m, 100m));

        context.ChangeTracker.Clear();

        var servicio = CrearServicio(context);

        // 'desde' con hora en ese día y 'hasta' sin hora (00:00:00 Unspecified, como llega por query string).
        var desde = new DateTime(2026, 12, 31, 10, 0, 0, DateTimeKind.Utc);
        var hastaSinHora = new DateTime(2026, 12, 31);

        var resultado = await servicio.ListarAsync(
            desde: desde,
            hasta: hastaSinHora,
            proveedorId: proveedorBuscado.Id);

        Assert.Equal(
            [ingresoFinDelDia.Id, ingresoEnInicio.Id],
            resultado.Select(r => r.Id));
    }

    public static TheoryData<DateTime, DateTime> RangosDesdePosteriorAHasta => new()
    {
        // 'hasta' sin hora se amplía a < 2027-01-01 00:00 UTC; 'desde' en 2027-01-01 ya lo supera.
        {
            new DateTime(2027, 1, 1),
            new DateTime(2026, 12, 31)
        },
        // 'hasta' con hora explícita usa límite inclusivo exacto; 'desde' posterior es inválido.
        {
            new DateTime(2026, 12, 31, 15, 1, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 31, 15, 0, 0, DateTimeKind.Utc)
        }
    };

    [Theory]
    [MemberData(nameof(RangosDesdePosteriorAHasta))]
    public async Task ListarAsync_DesdePosteriorAHasta_LanzaValidacionException(DateTime desde, DateTime hasta)
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var servicio = CrearServicio(context);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.ListarAsync(desde: desde, hasta: hasta));
    }

    // ---------- Métodos auxiliares ----------

    private static IngresoMercaderiaService CrearServicio(AppDbContext context)
    {
        return new IngresoMercaderiaService(context, new NegocioActualFalso(NegocioPrincipalId));
    }

    private static async Task SembrarNegociosAsync(AppDbContext context)
    {
        context.Negocios.AddRange(
            new Negocio { Id = NegocioPrincipalId, Nombre = "Negocio principal", Rubro = "Comercio" },
            new Negocio { Id = OtroNegocioId, Nombre = "Otro negocio", Rubro = "Comercio" });
        await context.SaveChangesAsync();
    }

    private static async Task<Proveedor> SembrarProveedorAsync(AppDbContext context, int negocioId, bool activo = true)
    {
        var proveedor = new Proveedor
        {
            NegocioId = negocioId,
            Nombre = $"Proveedor del negocio {negocioId}",
            Telefono = "11-4555-0000",
            Activo = activo
        };
        context.Proveedores.Add(proveedor);
        await context.SaveChangesAsync();
        return proveedor;
    }

    private static async Task<Producto> SembrarProductoAsync(
        AppDbContext context,
        int negocioId,
        string nombre,
        decimal stockInicial,
        bool activo = true)
    {
        var producto = new Producto
        {
            NegocioId = negocioId,
            Nombre = nombre,
            Precio = 1000m,
            StockActual = stockInicial,
            StockMinimo = 0m,
            Activo = activo
        };
        context.Productos.Add(producto);
        await context.SaveChangesAsync();
        return producto;
    }

    private static async Task<IngresoMercaderia> SembrarIngresoAsync(
        AppDbContext context,
        int negocioId,
        int proveedorId,
        DateTime fechaUtc,
        string? numeroComprobante,
        params (int ProductoId, decimal Cantidad, decimal CostoUnitario)[] lineas)
    {
        var detalles = lineas
            .Select(l => new DetalleIngreso
            {
                ProductoId = l.ProductoId,
                Cantidad = l.Cantidad,
                CostoUnitario = l.CostoUnitario
            })
            .ToList();

        var total = detalles.Sum(d => Math.Round(d.Cantidad * d.CostoUnitario, 2, MidpointRounding.AwayFromZero));

        var ingreso = new IngresoMercaderia
        {
            NegocioId = negocioId,
            ProveedorId = proveedorId,
            Fecha = fechaUtc,
            NumeroComprobante = numeroComprobante,
            Total = total,
            Detalles = detalles
        };

        context.IngresosMercaderia.Add(ingreso);
        await context.SaveChangesAsync();
        return ingreso;
    }
}
