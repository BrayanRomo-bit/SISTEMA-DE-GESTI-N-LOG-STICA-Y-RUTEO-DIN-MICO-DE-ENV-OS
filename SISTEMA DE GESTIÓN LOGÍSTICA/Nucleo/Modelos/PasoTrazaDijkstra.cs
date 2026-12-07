namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class PasoTrazaDijkstra
    {
        public int Iteracion { get; }
        public string IdNodoSeleccionado { get; }
        public double DistanciaAcumuladaKm { get; }
        public string RelajacionesAplicadas { get; }
        public string ResumenDistancias { get; }

        public PasoTrazaDijkstra(
            int iteracion,
            string idNodoSeleccionado,
            double distanciaAcumuladaKm,
            string relajacionesAplicadas,
            string resumenDistancias)
        {
            Iteracion = iteracion;
            IdNodoSeleccionado = idNodoSeleccionado;
            DistanciaAcumuladaKm = distanciaAcumuladaKm;
            RelajacionesAplicadas = relajacionesAplicadas;
            ResumenDistancias = resumenDistancias;
        }
    }
}
