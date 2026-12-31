using GestionComercial.Application.Categorias;
using GestionComercial.Application.Categorias.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GestionComercial.Api.Controllers;

/// <summary>
/// Endpoints HTTP para la administración de categorías.
/// No contiene lógica de negocio: delega cada operación en <see cref="ICategoriaService"/>.
/// </summary>
[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CategoriaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoriaDto>>> Listar(
        [FromQuery] bool incluirInactivas = false,
        CancellationToken cancellationToken = default)
    {
        var categorias = await _categoriaService.ListarAsync(incluirInactivas, cancellationToken);
        return Ok(categorias);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaDto>> ObtenerPorId(
        int id,
        CancellationToken cancellationToken = default)
    {
        var categoria = await _categoriaService.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(categoria);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CategoriaDto>> Crear(
        [FromBody] CrearCategoriaDto dto,
        CancellationToken cancellationToken = default)
    {
        var creada = await _categoriaService.CrearAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] ActualizarCategoriaDto dto,
        CancellationToken cancellationToken = default)
    {
        await _categoriaService.ActualizarAsync(id, dto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desactivar(
        int id,
        CancellationToken cancellationToken = default)
    {
        await _categoriaService.DesactivarAsync(id, cancellationToken);
        return NoContent();
    }
}
