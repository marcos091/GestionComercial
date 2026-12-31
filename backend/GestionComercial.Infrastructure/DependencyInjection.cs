using GestionComercial.Application.Common.Interfaces;
using GestionComercial.Infrastructure.Persistence;
using GestionComercial.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GestionComercial.Infrastructure;

/// <summary>
/// Métodos de extensión para registrar los servicios de la capa de infraestructura.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "No se encontró la cadena de conexión 'DefaultConnection'. Configurala en User Secrets o en las variables de entorno.");
        }

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Reutiliza la misma instancia scoped de AppDbContext cuando se pide IAppDbContext.
        services.AddScoped<IAppDbContext>(provider =>
            provider.GetRequiredService<AppDbContext>());

        services.AddScoped<INegocioActual, NegocioActualFijo>();

        return services;
    }
}
