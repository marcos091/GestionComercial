using GestionComercial.Application.Categorias;
using GestionComercial.Application.IngresosMercaderia;
using GestionComercial.Application.Productos;
using GestionComercial.Application.Proveedores;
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
        services.AddScoped<IProveedorService, ProveedorService>();
        services.AddScoped<IIngresoMercaderiaService, IngresoMercaderiaService>();

        return services;
    }
}
