using GestionComercial.Application.IngresosMercaderia;
using GestionComercial.Application.IngresosMercaderia.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace GestionComercial.Api.Controllers;

/// <summary>
/// Endpoints HTTP para los ingresos de mercadería.
/// No contiene lógica de negocio: delega cada operación en <see cref="IIngresoMercaderiaService"/>.
/// No hay PUT ni DELETE porque un ingreso registrado ya impactó en el stock y no se modifica.
/// </summary>
[ApiController]
[Route("api/ingresos-mercaderia")]
public class IngresosMercaderiaController : ControllerBase
{
    private readonly IIngresoMercaderiaService _ingresoService;

    public IngresosMercaderiaController(IIngresoMercaderiaService ingresoService)
    {
        _ingresoService = ingresoService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<IngresoResumenDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<IngresoResumenDto>>> Listar(
        [FromQuery] DateTime? desde = null,
        [FromQuery] DateTime? hasta = null,
        [FromQuery] int? proveedorId = null,
        CancellationToken cancellationToken = default)
    {
        var ingresos = await _ingresoService.ListarAsync(desde, hasta, proveedorId, cancellationToken);
        return Ok(ingresos);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(IngresoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IngresoDto>> ObtenerPorId(
        int id,
        CancellationToken cancellationToken = default)
    {
        var ingreso = await _ingresoService.ObtenerPorIdAsync(id, cancellationToken);
        return Ok(ingreso);
    }

    [HttpPost]
    [ProducesResponseType(typeof(IngresoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IngresoDto>> Registrar(
        [FromBody] CrearIngresoDto dto,
        CancellationToken cancellationToken = default)
    {
        var registrado = await _ingresoService.RegistrarAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = registrado.Id }, registrado);
    }
}
