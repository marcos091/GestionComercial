namespace GestionComercial.Application.Common.Exceptions;

/// <summary>
/// Excepción lanzada cuando un recurso solicitado no existe o no pertenece al negocio actual.
/// </summary>
public class NoEncontradoException : Exception
{
    public NoEncontradoException(string mensaje) : base(mensaje)
    {
    }
}
