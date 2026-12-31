namespace GestionComercial.Application.Productos.Dtos;

/// <summary>
/// Datos requeridos para dar de alta un nuevo producto.
/// </summary>
public record CrearProductoDto(
    string Nombre,
    int? CategoriaId,
    decimal Precio,
    decimal StockInicial,
    decimal StockMinimo,
    string? UnidadMedida);
