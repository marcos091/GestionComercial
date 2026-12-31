namespace GestionComercial.Application.Productos.Dtos;

/// <summary>
/// Representación pública de un producto devuelta por los casos de uso.
/// </summary>
public record ProductoDto(
    int Id,
    string Nombre,
    int? CategoriaId,
    string? CategoriaNombre,
    decimal Precio,
    decimal StockActual,
    decimal StockMinimo,
    string UnidadMedida,
    bool Activo,
    bool StockBajo);
