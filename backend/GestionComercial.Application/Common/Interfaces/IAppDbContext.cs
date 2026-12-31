using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionComercial.Application.Common.Interfaces;

/// <summary>
/// Abstracción del contexto de base de datos para que la capa de aplicación
/// pueda consultar y guardar cambios sin depender de Infrastructure ni de PostgreSQL.
/// </summary>
public interface IAppDbContext
{
    DbSet<Negocio> Negocios { get; }
    DbSet<Categoria> Categorias { get; }
    DbSet<Producto> Productos { get; }
    DbSet<Proveedor> Proveedores { get; }
    DbSet<IngresoMercaderia> IngresosMercaderia { get; }
    DbSet<DetalleIngreso> DetallesIngreso { get; }
    DbSet<Pedido> Pedidos { get; }
    DbSet<DetallePedido> DetallesPedido { get; }
    DbSet<MovimientoStock> MovimientosStock { get; }
    DbSet<MovimientoCaja> MovimientosCaja { get; }
    DbSet<Usuario> Usuarios { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
