using GestionComercial.Application.Categorias;
using GestionComercial.Application.Productos;
using Microsoft.Extensions.DependencyInjection;

namespace GestionComercial.Application;

/// <summary>
/// Métodos de extensión para registrar los servicios de la capa de aplicación.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IProductoService, ProductoService>();

        return services;
    }
}
