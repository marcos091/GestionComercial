using GestionComercial.Application.Proveedores;
using GestionComercial.Application.Proveedores.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GestionComercial.Api.Controllers;

/// <summary>
/// Endpoints HTTP para la administración de proveedores.
/// No contiene lógica de negocio: delega cada operación en <see cref="IProveedorService"/>.
/// </summary>
[ApiController]
[Route("api/proveedores")]
public class ProveedoresController : ControllerBase
{
    private readonly IProveedorService _proveedorService;

    public ProveedoresController(IProveedorService proveedorService)
    {
        _proveedorService = proveedorService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProveedorDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProveedorDto>>> Listar(
        [FromQuery] bool incluirInactivos = false,
        CancellationToken cancellationToken = default)
    {
        var proveedores = await _proveedorService.ListarAsync(incluirInactivos, cancellationToken);
        return Ok(proveedores);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProveedorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProveedorDto>> ObtenerPorId(
        int id,
        CancellationToken cancellationToken = default)
    {
        var proveedor = await _proveedorService.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(proveedor);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProveedorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProveedorDto>> Crear(
        [FromBody] CrearProveedorDto dto,
        CancellationToken cancellationToken = default)
    {
        var creado = await _proveedorService.CrearAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] ActualizarProveedorDto dto,
        CancellationToken cancellationToken = default)
    {
        await _proveedorService.ActualizarAsync(id, dto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desactivar(
        int id,
        CancellationToken cancellationToken = default)
    {
        await _proveedorService.DesactivarAsync(id, cancellationToken);
        return NoContent();
    }
}
