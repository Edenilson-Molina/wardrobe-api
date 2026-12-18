namespace Wardrobe.Core.Enums;

public enum ActividadProduccion
{
    Corte = 1,
    Costura = 2,
    Prueba = 3,
    Ajustes = 4,
    RevisionFinal = 5
}

public enum EstadoTareaProduccion
{
    Bloqueada = 0,
    Disponible = 1,
    EnProgreso = 2,
    Pausada = 3,
    Completada = 4,
    NoRequerida = 5
}

public enum OrigenRegistroTiempo
{
    Automatico = 0,
    Manual = 1,
    Corregido = 2
}
