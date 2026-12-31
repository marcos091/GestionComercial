using GestionComercial.Application.Common.Interfaces;

namespace GestionComercial.Infrastructure.Services;

/// <summary>
/// Implementación temporal de <see cref="INegocioActual"/> que devuelve siempre el negocio 1.
/// Se reemplazará cuando se implemente la autenticación y el login en el Bloque 8.
/// </summary>
public class NegocioActualFijo : INegocioActual
{
    // Temporal hasta implementar el login del Bloque 8.
    public int NegocioId => 1;
}
