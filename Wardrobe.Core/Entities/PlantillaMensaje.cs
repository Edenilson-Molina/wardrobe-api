using Wardrobe.Core.Common;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class PlantillaMensaje : BaseEntity
{
    public string Codigo { get; private set; } = string.Empty;
    public string Titulo { get; private set; } = string.Empty;
    public string Cuerpo { get; private set; } = string.Empty;
    public bool Activa { get; private set; } = true;

    private PlantillaMensaje() { }

    public PlantillaMensaje(
        string codigo,
        string titulo,
        string cuerpo,
        bool activa = true,
        Guid? usuarioId = null)
    {
        if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(cuerpo))
        {
            throw new DomainException("El código, título y cuerpo de la plantilla son obligatorios.");
        }

        Codigo = codigo.Trim().ToUpperInvariant();
        Titulo = titulo.Trim();
        Cuerpo = cuerpo.Trim();
        Activa = activa;
        RegistrarCreacion(usuarioId);
    }
}
