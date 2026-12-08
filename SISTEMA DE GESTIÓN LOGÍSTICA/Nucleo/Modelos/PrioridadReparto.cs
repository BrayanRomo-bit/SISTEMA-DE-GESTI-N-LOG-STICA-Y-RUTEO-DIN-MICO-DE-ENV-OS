namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public enum PrioridadReparto
    {
        UrgenciaFifo = 1,
        UrgenciaYMayorPeso = 2,
        UrgenciaYMayorVolumen = 3,
        PesoYVolumenCombinado = 4
    }
}
