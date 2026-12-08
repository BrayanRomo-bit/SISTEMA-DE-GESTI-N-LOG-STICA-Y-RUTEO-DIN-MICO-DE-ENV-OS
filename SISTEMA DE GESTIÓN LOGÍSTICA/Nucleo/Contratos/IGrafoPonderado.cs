using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos
{
    public interface IGrafoPonderado : IDisposable
    {
        int CantidadNodos { get; }
        int CantidadAristas { get; }
        void AgregarNodo(NodoDistribucion nodo);
        bool EliminarNodo(string idNodo);
        void AgregarArista(AristaVial arista, bool esBidireccional = true);
        bool EliminarArista(string idOrigen, string idDestino, bool esBidireccional = true);
        int ObtenerIndiceNodo(string idNodo);
        NodoDistribucion ObtenerNodoPorIndice(int indice);
        NodoDistribucion? BuscarNodo(string idNodo);
        NodoDistribucion[] ObtenerTodosLosNodos();
        AristaVial[] ObtenerAdyacentesPorIndice(int indice);
        AristaVial[] ObtenerTodasLasAristas();
        double[,] ObtenerMatrizAdyacencia();
        void AplicarMatrizAdyacencia(double[,] matrizDistancias, bool esBidireccional = true);
        void Limpiar();
    }
}
