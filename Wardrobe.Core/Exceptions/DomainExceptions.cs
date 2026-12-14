namespace Wardrobe.Core.Exceptions;

/// <summary>
/// Excepción para violaciones de reglas o invariantes del dominio.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}

/// <summary>
/// Excepción cuando un recurso solicitado no existe.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

/// <summary>
/// Excepción cuando el usuario autenticado no tiene permiso para la operación.
/// </summary>
public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message)
    {
    }
}
