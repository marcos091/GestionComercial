using GestionComercial.Application.Productos;
using GestionComercial.Application.Productos.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GestionComercial.Api.Controllers;

/// <summary>
/// Endpoints HTTP para la administración de productos.
/// No contiene lógica de negocio: delega cada operación en <see cref="IProductoService"/>.
/// </summary>
[ApiController]
[Route("api/productos")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _productoService;

    public ProductosController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductoDto>>> Listar(
        [FromQuery] bool incluirInactivos = false,
        [FromQuery] int? categoriaId = null,
        CancellationToken cancellationToken = default)
    {
        var productos = await _productoService.ListarAsync(
            incluirInactivos,
            categoriaId,
            cancellationToken);

        return Ok(productos);
    }

    [HttpGet("stock-bajo")]
    [ProducesResponseType(typeof(IReadOnlyList<ProductoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductoDto>>> ListarStockBajo(
        CancellationToken cancellationToken = default)
    {
        var productos = await _productoService.ListarStockBajoAsync(cancellationToken);
        return Ok(productos);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductoDto>> ObtenerPorId(
        int id,
        CancellationToken cancellationToken = default)
    {
        var producto = await _productoService.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(producto);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProductoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductoDto>> Crear(
        [FromBody] CrearProductoDto dto,
        CancellationToken cancellationToken = default)
    {
        var creado = await _productoService.CrearAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] ActualizarProductoDto dto,
        CancellationToken cancellationToken = default)
    {
        await _productoService.ActualizarAsync(id, dto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desactivar(
        int id,
        CancellationToken cancellationToken = default)
    {
        await _productoService.DesactivarAsync(id, cancellationToken);
        return NoContent();
    }
}
