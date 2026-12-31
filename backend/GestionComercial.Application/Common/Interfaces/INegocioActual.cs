namespace GestionComercial.Application.Common.Interfaces;

/// <summary>
/// Provee el identificador del negocio activo en la operación actual.
/// Permite aislar los datos entre distintos comercios en todas las consultas y comandos.
/// </summary>
public interface INegocioActual
{
    int NegocioId { get; }
}
