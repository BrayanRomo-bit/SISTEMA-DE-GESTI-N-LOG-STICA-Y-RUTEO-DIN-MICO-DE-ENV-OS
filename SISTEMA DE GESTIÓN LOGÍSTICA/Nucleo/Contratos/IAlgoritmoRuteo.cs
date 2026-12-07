using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos
{
    public interface IAlgoritmoRuteo
    {
        ResultadoDijkstra CalcularRutaOptima(IGrafoPonderado grafo, string idOrigen, string idDestino, IReconstructorRuta? reconstructorExterno = null);
    }
}
