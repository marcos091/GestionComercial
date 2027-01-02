using GestionComercial.Application.Common.Exceptions;
using GestionComercial.Application.Tests.Common;
using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace GestionComercial.Application.Tests.Productos;

/// <summary>
/// Pruebas sobre la configuración de concurrencia optimista en <see cref="Producto"/>
/// y la traducción de errores de concurrencia en <c>AppDbContext</c>.
/// </summary>
public class ProductoConcurrenciaTests
{
    [Fact]
    public void Modelo_ProductoVersion_EstaConfiguradoComoRowVersion()
    {
        using var context = AppDbContextFactory.CrearEnMemoria();

        var tipoProducto = context.Model.FindEntityType(typeof(Producto));
        Assert.NotNull(tipoProducto);

        var propiedadVersion = tipoProducto.FindProperty(nameof(Producto.Version));
        Assert.NotNull(propiedadVersion);
        Assert.Equal(typeof(uint), propiedadVersion.ClrType);
        Assert.True(propiedadVersion.IsConcurrencyToken);
        Assert.Equal(ValueGenerated.OnAddOrUpdate, propiedadVersion.ValueGenerated);
    }

    // Nota: la colisión entre dos UPDATE simultáneos sobre Producto.StockActual mediante la columna
    // de sistema xmin solo se puede verificar contra PostgreSQL real, porque el proveedor EF Core InMemory
    // no posee la columna xmin ni incrementa automáticamente propiedades ValueGeneratedOnAddOrUpdate (IsRowVersion)
    // en cada actualización. No forzamos ese caso manipulando artificialmente el ChangeTracker.
    [Fact]
    public async Task SaveChangesAsync_ConflictoDeConcurrenciaEnProducto_TraduceAConflictoException()
    {
        var nombreBase = Guid.NewGuid().ToString();

        int productoId;
        await using (var contextoSemilla = AppDbContextFactory.CrearEnMemoria(nombreBase))
        {
            var producto = new Producto
            {
                NegocioId = 1,
                Nombre = "Cuaderno A4",
                Precio = 1500m,
                StockActual = 10m,
                StockMinimo = 2m,
                UnidadMedida = "unidad",
                Activo = true
            };
            contextoSemilla.Productos.Add(producto);
            await contextoSemilla.SaveChangesAsync();
            productoId = producto.Id;
        }

        await using var contextoOperacionA = AppDbContextFactory.CrearEnMemoria(nombreBase);
        await using var contextoOperacionB = AppDbContextFactory.CrearEnMemoria(nombreBase);

        // Ambas operaciones leen el mismo producto antes de que la otra guarde cambios.
        var productoEnA = await contextoOperacionA.Productos.SingleAsync(p => p.Id == productoId);
        var productoEnB = await contextoOperacionB.Productos.SingleAsync(p => p.Id == productoId);

        // La operación A elimina el registro en el store compartido mientras B todavía lo tiene cargado.
        contextoOperacionA.Productos.Remove(productoEnA);
        await contextoOperacionA.SaveChangesAsync();

        // Cuando la operación B intenta actualizar StockActual, EF Core InMemory detecta el conflicto
        // y lanza DbUpdateConcurrencyException, que AppDbContext traduce a ConflictoException.
        productoEnB.StockActual = 8m;

        var excepcion = await Assert.ThrowsAsync<ConflictoException>(
            () => contextoOperacionB.SaveChangesAsync());

        Assert.Equal(
            "El stock del producto fue modificado por otra operación. Volvé a intentar.",
            excepcion.Message);
        Assert.IsAssignableFrom<DbUpdateConcurrencyException>(excepcion.InnerException);
    }
}
