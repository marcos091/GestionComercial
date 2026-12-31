namespace GestionComercial.Application.Productos.Dtos;

/// <summary>
/// Datos permitidos para actualizar un producto existente.
/// No incluye stock porque toda variación de inventario debe quedar registrada como movimiento.
/// </summary>
public record ActualizarProductoDto(
    string Nombre,
    int? CategoriaId,
    decimal Precio,
    decimal StockMinimo,
    string? UnidadMedida);
