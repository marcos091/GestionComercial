namespace GestionComercial.Application.Categorias.Dtos;

/// <summary>
/// Representación pública de una categoría devuelta por los casos de uso.
/// </summary>
public record CategoriaDto(int Id, string Nombre, bool Activo);
