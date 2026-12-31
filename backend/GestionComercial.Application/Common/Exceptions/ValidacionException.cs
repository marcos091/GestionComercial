namespace GestionComercial.Application.Common.Exceptions;

/// <summary>
/// Excepción lanzada cuando se incumple una regla de validación de negocio.
/// </summary>
public class ValidacionException : Exception
{
    public ValidacionException(string mensaje) : base(mensaje)
    {
    }
}
