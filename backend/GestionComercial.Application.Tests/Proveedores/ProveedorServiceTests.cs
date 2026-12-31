using GestionComercial.Application.Common.Exceptions;
using GestionComercial.Application.Proveedores;
using GestionComercial.Application.Proveedores.Dtos;
using GestionComercial.Application.Tests.Common;
using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionComercial.Application.Tests.Proveedores;

/// <summary>
/// Pruebas unitarias de reglas de negocio para <see cref="ProveedorService"/>.
/// </summary>
public class ProveedorServiceTests
{
    private const int NegocioPrincipalId = 1;
    private const int OtroNegocioId = 2;

    [Fact]
    public async Task CrearAsync_CuitConGuiones_GuardaSoloDigitos()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProveedorService(context, negocioActual);

        var dto = new CrearProveedorDto(
            Nombre: "Distribuidora Norte",
            Telefono: "11-4555-0100",
            Cuit: " 30-71234567-9 ");

        var resultado = await servicio.CrearAsync(dto);

        var proveedorEnDb = await context.Proveedores
            .AsNoTracking()
            .SingleAsync(p => p.Id == resultado.Id);

        Assert.Equal("Distribuidora Norte", resultado.Nombre);
        Assert.Equal("30712345679", resultado.Cuit);
        Assert.True(resultado.Activo);

        Assert.Equal(NegocioPrincipalId, proveedorEnDb.NegocioId);
        Assert.Equal("Distribuidora Norte", proveedorEnDb.Nombre);
        Assert.Equal("11-4555-0100", proveedorEnDb.Telefono);
        Assert.Equal("30712345679", proveedorEnDb.Cuit);
        Assert.True(proveedorEnDb.Activo);
    }

    [Theory]
    [InlineData("30-7123456-9")]
    [InlineData("12345")]
    [InlineData("30-712345678-9")]
    [InlineData("30-7123456A-9")]
    [InlineData("30.71234567.9")]
    public async Task CrearAsync_CuitConLongitudInvalida_LanzaValidacionException(string cuitInvalido)
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProveedorService(context, negocioActual);

        var dto = new CrearProveedorDto(
            Nombre: "Mayorista Central",
            Telefono: "11-4555-0200",
            Cuit: cuitInvalido);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.CrearAsync(dto));
    }

    [Fact]
    public async Task CrearAsync_CuitDuplicadoEnElNegocio_LanzaValidacionException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProveedorService(context, negocioActual);

        await servicio.CrearAsync(new CrearProveedorDto(
            Nombre: "Proveedor Uno",
            Telefono: "11-4555-0300",
            Cuit: "30-71234567-9"));

        // Mismo CUIT sin guiones en el mismo negocio: debe detectarse como duplicado tras normalizar.
        var duplicadoSinGuiones = new CrearProveedorDto(
            Nombre: "Proveedor Dos",
            Telefono: "11-4555-0301",
            Cuit: "30712345679");

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.CrearAsync(duplicadoSinGuiones));
    }

    [Fact]
    public async Task CrearAsync_NombreDuplicadoActivo_LanzaValidacionException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProveedorService(context, negocioActual);

        await servicio.CrearAsync(new CrearProveedorDto(
            Nombre: "Comercial del Sur",
            Telefono: "11-4555-0400",
            Cuit: null));

        var duplicadoConVariaciones = new CrearProveedorDto(
            Nombre: "   comercial del sur  ",
            Telefono: "11-4555-0401",
            Cuit: null);

        await Assert.ThrowsAsync<ValidacionException>(() => servicio.CrearAsync(duplicadoConVariaciones));
    }

    [Fact]
    public async Task ObtenerPorIdAsync_ProveedorDeOtroNegocio_LanzaNoEncontradoException()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var proveedorAjeno = new Proveedor
        {
            NegocioId = OtroNegocioId,
            Nombre = "Proveedor exclusivo otro negocio",
            Telefono = "11-4555-0500",
            Cuit = "30709876543",
            Activo = true
        };
        context.Proveedores.Add(proveedorAjeno);
        await context.SaveChangesAsync();

        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProveedorService(context, negocioActual);

        await Assert.ThrowsAsync<NoEncontradoException>(() => servicio.ObtenerPorIdAsync(proveedorAjeno.Id));
    }

    [Fact]
    public async Task DesactivarAsync_MarcaActivoFalse()
    {
        await using var context = AppDbContextFactory.CrearEnMemoria();
        var negocioActual = new NegocioActualFalso(NegocioPrincipalId);
        var servicio = new ProveedorService(context, negocioActual);

        var creado = await servicio.CrearAsync(new CrearProveedorDto(
            Nombre: "Logística Oeste",
            Telefono: "11-4555-0600",
            Cuit: "30-70112233-4"));

        await servicio.DesactivarAsync(creado.Id);

        var proveedorEnDb = await context.Proveedores
            .AsNoTracking()
            .SingleAsync(p => p.Id == creado.Id);

        Assert.False(proveedorEnDb.Activo);
    }
}
