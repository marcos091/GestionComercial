using GestionComercial.Application.Common.Interfaces;

namespace GestionComercial.Application.Tests.Common;

/// <summary>
/// Implementación falsa de <see cref="INegocioActual"/> para aislar pruebas unitarias por negocio.
/// </summary>
internal sealed class NegocioActualFalso : INegocioActual
{
    public NegocioActualFalso(int negocioId)
    {
        NegocioId = negocioId;
    }

    public int NegocioId { get; set; }
}
