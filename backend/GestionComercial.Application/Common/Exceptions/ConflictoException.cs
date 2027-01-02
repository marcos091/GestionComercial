namespace GestionComercial.Application.Common.Exceptions;

/// <summary>
/// Excepción lanzada cuando una operación entra en conflicto con el estado actual del recurso,
/// por ejemplo ante una modificación concurrente.
/// </summary>
public class ConflictoException : Exception
{
    public ConflictoException(string mensaje) : base(mensaje)
    {
    }

    public ConflictoException(string mensaje, Exception innerException) : base(mensaje, innerException)
    {
    }
}
