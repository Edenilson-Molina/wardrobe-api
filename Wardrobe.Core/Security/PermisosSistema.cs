namespace Wardrobe.Core.Security;

/// <summary>
/// Códigos de permisos granulares del sistema.
/// </summary>
public static class PermisosSistema
{
    public const string PreciosEditar = "PRECIOS_EDITAR";
    public const string PagosAnular = "PAGOS_ANULAR";
    public const string TiemposCorregir = "TIEMPOS_CORREGIR";
    public const string ActividadesOmitir = "ACTIVIDADES_OMITIR";
    public const string AnticiposExonerar = "ANTICIPOS_EXONERAR";
    public const string PlanesConfirmar = "PLANES_CONFIRMAR";
    public const string EntregasRegistrar = "ENTREGAS_REGISTRAR";

    public static readonly IReadOnlyList<(string Code, string Nombre)> Todos =
    [
        (PreciosEditar, "Cambiar precios acordados"),
        (PagosAnular, "Anular o revertir pagos"),
        (TiemposCorregir, "Corregir tiempos de sesiones de trabajo"),
        (ActividadesOmitir, "Omitir actividades del flujo fijo con justificación"),
        (AnticiposExonerar, "Autorizar pedidos sin anticipo"),
        (PlanesConfirmar, "Confirmar planes semanales"),
        (EntregasRegistrar, "Registrar entregas de pedidos")
    ];
}

/// <summary>
/// Roles base del taller definidos en el alcance del proyecto.
/// </summary>
public static class RolesSistema
{
    public const string Administrador = "ADMINISTRADOR";
    public const string Sastre = "SASTRE";
    public const string Recepcion = "RECEPCION";
    public const string Operativo = "OPERATIVO";
}
