using GestionComercial.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestionComercial.Application.Tests.Common;

/// <summary>
/// Crea instancias aisladas de <see cref="AppDbContext"/> en memoria para cada prueba.
/// </summary>
internal static class AppDbContextFactory
{
    public static AppDbContext CrearEnMemoria()
    {
        var opciones = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(opciones);
    }
}
