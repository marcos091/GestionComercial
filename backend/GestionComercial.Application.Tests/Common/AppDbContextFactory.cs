using GestionComercial.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestionComercial.Application.Tests.Common;

/// <summary>
/// Crea instancias de <see cref="AppDbContext"/> en memoria para pruebas.
/// </summary>
internal static class AppDbContextFactory
{
    public static AppDbContext CrearEnMemoria()
    {
        return CrearEnMemoria(Guid.NewGuid().ToString());
    }

    /// <summary>
    /// Permite crear múltiples contextos conectados a la misma base en memoria
    /// para simular accesos concurrentes en pruebas.
    /// </summary>
    public static AppDbContext CrearEnMemoria(string nombreBaseDatos)
    {
        var opciones = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(nombreBaseDatos)
            .Options;

        return new AppDbContext(opciones);
    }
}
