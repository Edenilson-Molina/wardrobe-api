namespace Wardrobe.Core.Enums;

public enum EstadoCotizacion
{
    Borrador = 0,
    Enviada = 1,
    Aceptada = 2,
    Rechazada = 3,
    Vencida = 4
}

public enum EstadoPedido
{
    Confirmado = 0,
    EnProduccion = 1,
    Terminado = 2,
    Entregado = 3,
    Cancelado = 4
}

public enum EstadoPrendaPedido
{
    Pendiente = 0,
    EnProduccion = 1,
    Terminada = 2,
    Entregada = 3
}

public enum TipoAjustePrecio
{
    Ninguno = 0,
    Fijo = 1,
    Porcentual = 2
}

public enum ComplejidadDiseno
{
    Basica = 0,
    Media = 1,
    Alta = 2
}

public enum GeneroPrenda
{
    Hombre = 0,
    Mujer = 1,
    Unisex = 2
}
