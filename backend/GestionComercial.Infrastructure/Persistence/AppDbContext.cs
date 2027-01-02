using GestionComercial.Application.Common.Exceptions;
using GestionComercial.Application.Common.Interfaces;
using GestionComercial.Domain.Entities;
using GestionComercial.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace GestionComercial.Infrastructure.Persistence;

/// <summary>
/// Contexto principal de Entity Framework Core para la base de datos de GestionComercial.
/// </summary>
public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Negocio> Negocios => Set<Negocio>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<IngresoMercaderia> IngresosMercaderia => Set<IngresoMercaderia>();
    public DbSet<DetalleIngreso> DetallesIngreso => Set<DetalleIngreso>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();
    public DbSet<MovimientoStock> MovimientosStock => Set<MovimientoStock>();
    public DbSet<MovimientoCaja> MovimientosCaja => Set<MovimientoCaja>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var mensaje = ex.Entries.Any(e => e.Entity is Producto)
                ? "El stock del producto fue modificado por otra operación. Volvé a intentar."
                : "El registro fue modificado por otra operación simultánea. Volvé a intentar.";

            throw new ConflictoException(mensaje, ex);
        }
        catch (DbUpdateException ex) when (EsViolacionDeComprobanteUnico(ex))
        {
            var comprobante = ex.Entries
                .Select(e => e.Entity)
                .OfType<IngresoMercaderia>()
                .FirstOrDefault()
                ?.NumeroComprobante;

            var mensaje = string.IsNullOrWhiteSpace(comprobante)
                ? "Ya existe un ingreso con ese número de comprobante para este proveedor."
                : $"Ya existe un ingreso con el comprobante '{comprobante}' para este proveedor.";

            throw new ValidacionException(mensaje);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica automáticamente todas las clases IEntityTypeConfiguration<T> de este ensamblado.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    /// <summary>
    /// Detecta si el error de persistencia corresponde a una violación de unicidad de PostgreSQL (23505)
    /// provocada específicamente por el índice de comprobante duplicado en ingresos de mercadería.
    /// </summary>
    private static bool EsViolacionDeComprobanteUnico(DbUpdateException ex)
    {
        var pgEx = BuscarPostgresException(ex);

        return pgEx is not null
            && pgEx.SqlState == PostgresErrorCodes.UniqueViolation
            && string.Equals(
                pgEx.ConstraintName,
                IngresoMercaderiaConfiguration.IndiceComprobanteUnico,
                StringComparison.OrdinalIgnoreCase);
    }

    private static PostgresException? BuscarPostgresException(Exception ex)
    {
        for (var actual = ex.InnerException; actual is not null; actual = actual.InnerException)
        {
            if (actual is PostgresException pgEx)
            {
                return pgEx;
            }
        }

        return null;
    }
}
