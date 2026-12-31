using GestionComercial.Application.Common.Exceptions;
using GestionComercial.Application.Productos;
using GestionComercial.Application.Productos.Dtos;
using GestionComercial.Application.Tests.Common;
using GestionComercial.Domain.Entities;
using GestionComercial.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GestionComercial.Application.Tests.Productos;

/// <summary>
/// Pruebas unitarias de reglas de negocio para <see cref="ProductoService"/>.
/// </summary>
public class ProductoServiceTests
{
    private const int NegocioPrincipalId = 1;
    private const int OtroNegocioId = 2;

    [Fact]
    public async Task CrearAsync_ConStockInicial_RegistraMovimientoDeAjuste()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProductoService(context, negocioActual);

        const decimal stockInicial = 25m;
        var dto = new CrearProductoDto(
            Nombre: "Cuaderno A4",
            CategoriaId: null,
            Precio: 1500m,
            StockInicial: stockInicial,
            StockMinimo: 5m,
            UnidadMedida: "unidad");

        var antesDeCrear = DateTime.UtcNow;
        var resultado = await servicio.CrearAsync(dto);
        var despuesDeCrear = DateTime.UtcNow;

        var productoEnDb = await context.Productos
            .AsNoTracking()
            .SingleAsync(p => p.Id == resultado.Id);

        Assert.Equal("Cuaderno A4", productoEnDb.Nombre);
        Assert.Equal(NegocioPrincipalId, productoEnDb.NegocioId);
        Assert.Equal(stockInicial, productoEnDb.StockActual);
        Assert.Equal(stockInicial, resultado.StockActual);
        Assert.True(productoEnDb.Activo);

        var movimientos = await context.MovimientosStock
            .AsNoTracking()
            .ToListAsync();

        var movimiento = Assert.Single(movimientos);
        Assert.Equal(TipoMovimientoStock.Ajuste, movimiento.Tipo);
        Assert.Equal(stockInicial, movimiento.Cantidad);
        Assert.Equal("Stock inicial", movimiento.Motivo);
        Assert.Equal(NegocioPrincipalId, movimiento.NegocioId);
        Assert.Equal(resultado.Id, movimiento.ProductoId);
        Assert.Equal(DateTimeKind.Utc, movimiento.Fecha.Kind);
        Assert.InRange(movimiento.Fecha, antesDeCrear, despuesDeCrear);
    }

    [Fact]
    public async Task CrearAsync_ConStockInicialCero_NoRegistraMovimientoDeStock()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProductoService(context, negocioActual);

        var dto = new CrearProductoDto(
            Nombre: "Regla plástica",
            CategoriaId: null,
            Precio: 400m,
            StockInicial: 0m,
            StockMinimo: 2m,
            UnidadMedida: "unidad");

        var resultado = await servicio.CrearAsync(dto);

        Assert.Equal(0m, resultado.StockActual);
        Assert.Empty(await context.MovimientosStock.AsNoTracking().ToListAsync());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public async Task CrearAsync_PrecioCeroONegativo_LanzaValidacionException(decimal precioInvalido)
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProductoService(context, negocioActual);

        var dto = new CrearProductoDto(
            Nombre: "Lapicera azul",
            CategoriaId: null,
            Precio: precioInvalido,
            StockInicial: 5m,
            StockMinimo: 1m,
            UnidadMedida: "unidad");

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.CrearAsync(dto));
    }

    [Fact]
    public async Task CrearAsync_NombreDuplicadoActivo_LanzaValidacionException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProductoService(context, negocioActual);

        await servicio.CrearAsync(new CrearProductoDto(
            Nombre: "Resma A4",
            CategoriaId: null,
            Precio: 4500m,
            StockInicial: 10m,
            StockMinimo: 3m,
            UnidadMedida: "paquete"));

        var duplicadoConVariaciones = new CrearProductoDto(
            Nombre: "   resma a4  ",
            CategoriaId: null,
            Precio: 4800m,
            StockInicial: 2m,
            StockMinimo: 1m,
            UnidadMedida: "paquete");

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.CrearAsync(duplicadoConVariaciones));
    }

    [Fact]
    public async Task CrearAsync_CategoriaDeOtroNegocio_LanzaValidacionException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var categoriaAjena = new Categoria
        {
            NegocioId = OtroNegocioId,
            Nombre = "Papelería",
            Activo = true
        };
        context.Categorias.Add(categoriaAjena);
        await context.SaveChangesAsync();

        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProductoService(context, negocioActual);

        var dto = new CrearProductoDto(
            Nombre: "Carpeta clasificadora",
            CategoriaId: categoriaAjena.Id,
            Precio: 1200m,
            StockInicial: 4m,
            StockMinimo: 2m,
            UnidadMedida: "unidad");

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.CrearAsync(dto));
    }

    [Fact]
    public async Task ActualizarAsync_NoModificaStockActual()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProductoService(context, negocioActual);

        var creado = await servicio.CrearAsync(new CrearProductoDto(
            Nombre: "Marcador negro",
            CategoriaId: null,
            Precio: 800m,
            StockInicial: 15m,
            StockMinimo: 3m,
            UnidadMedida: "unidad"));

        var dtoActualizacion = new ActualizarProductoDto(
            Nombre: "Marcador permanente negro",
            CategoriaId: null,
            Precio: 950m,
            StockMinimo: 6m,
            UnidadMedida: "caja");

        await servicio.ActualizarAsync(creado.Id, dtoActualizacion);

        var productoActualizado = await context.Productos
            .AsNoTracking()
            .SingleAsync(p => p.Id == creado.Id);

        Assert.Equal("Marcador permanente negro", productoActualizado.Nombre);
        Assert.Equal(950m, productoActualizado.Precio);
        Assert.Equal(6m, productoActualizado.StockMinimo);
        Assert.Equal("caja", productoActualizado.UnidadMedida);
        Assert.Equal(15m, productoActualizado.StockActual);
    }

    [Fact]
    public async Task ListarStockBajoAsync_DevuelveSoloProductosConStockMenorOIgualAlMinimo()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        context.Productos.AddRange(
            new Producto
            {
                NegocioId = NegocioPrincipalId,
                Nombre = "Artículo stock menor",
                Precio = 500m,
                StockActual = 2m,
                StockMinimo = 5m,
                UnidadMedida = "unidad",
                Activo = true
            },
            new Producto
            {
                NegocioId = NegocioPrincipalId,
                Nombre = "Artículo stock igual",
                Precio = 600m,
                StockActual = 5m,
                StockMinimo = 5m,
                UnidadMedida = "unidad",
                Activo = true
            },
            new Producto
            {
                NegocioId = NegocioPrincipalId,
                Nombre = "Artículo stock mayor",
                Precio = 700m,
                StockActual = 10m,
                StockMinimo = 5m,
                UnidadMedida = "unidad",
                Activo = true
            },
            new Producto
            {
                NegocioId = NegocioPrincipalId,
                Nombre = "Artículo inactivo stock bajo",
                Precio = 800m,
                StockActual = 1m,
                StockMinimo = 5m,
                UnidadMedida = "unidad",
                Activo = false
            },
            new Producto
            {
                NegocioId = OtroNegocioId,
                Nombre = "Artículo otro negocio stock bajo",
                Precio = 900m,
                StockActual = 1m,
                StockMinimo = 5m,
                UnidadMedida = "unidad",
                Activo = true
            });
        await context.SaveChangesAsync();

        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProductoService(context, negocioActual);

        var resultado = await servicio.ListarStockBajoAsync();

        Assert.Equal(2, resultado.Count);
        Assert.All(resultado, p => Assert.True(p.StockBajo));
        Assert.Collection(
            resultado,
            primero => Assert.Equal("Artículo stock igual", primero.Nombre),
            segundo => Assert.Equal("Artículo stock menor", segundo.Nombre));
    }

    [Fact]
    public async Task ObtenerPorIdAsync_ProductoDeOtroNegocio_LanzaNoEncontradoException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var productoAjeno = new Producto
        {
            NegocioId = OtroNegocioId,
            Nombre = "Artículo exclusivo otro negocio",
            Precio = 1000m,
            StockActual = 8m,
            StockMinimo = 2m,
            UnidadMedida = "unidad",
            Activo = true
        };
        context.Productos.Add(productoAjeno);
        await context.SaveChangesAsync();

        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProductoService(context, negocioActual);

        await Assert.ThrowsAsync<NoEncontradoException>(() => servicio.ObtenerPorIdAsync(productoAjeno.Id));
    }

    [Fact]
    public async Task DesactivarAsync_MarcaActivoFalse()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProductoService(context, negocioActual);

        var creado = await servicio.CrearAsync(new CrearProductoDto(
            Nombre: "Cinta adhesiva",
            CategoriaId: null,
            Precio: 350m,
            StockInicial: 4m,
            StockMinimo: 1m,
            UnidadMedida: "unidad"));

        await servicio.DesactivarAsync(creado.Id);

        var productoEnDb = await context.Productos
            .AsNoTracking()
            .SingleAsync(p => p.Id == creado.Id);

        Assert.False(productoEnDb.Activo);
    }

    [Fact]
    public async Task DesactivarAsync_ProductoYaDesactivado_MantieneActivoFalseSinError()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProductoService(context, negocioActual);

        var creado = await servicio.CrearAsync(new CrearProductoDto(
            Nombre: "Tijera escolar",
            CategoriaId: null,
            Precio: 900m,
            StockInicial: 3m,
            StockMinimo: 1m,
            UnidadMedida: "unidad"));

        await servicio.DesactivarAsync(creado.Id);
        await servicio.DesactivarAsync(creado.Id);

        var productoEnDb = await context.Productos
            .AsNoTracking()
            .SingleAsync(p => p.Id == creado.Id);

        Assert.False(productoEnDb.Activo);
    }
}
