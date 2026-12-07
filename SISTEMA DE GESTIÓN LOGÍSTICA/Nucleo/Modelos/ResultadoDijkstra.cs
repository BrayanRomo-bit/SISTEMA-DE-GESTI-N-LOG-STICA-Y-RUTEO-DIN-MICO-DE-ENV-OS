namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class ResultadoDijkstra
    {
        public string IdOrigen { get; }
        public string IdDestino { get; }
        public bool EsAlcanzable { get; }
        public double DistanciaTotalKm { get; }
        public double TiempoTotalEstimadoMin { get; }
        public string[] RutaNodos { get; }
        public double[] VectorDistancias { get; }
        public int[] VectorPredecesores { get; }
        public string[] EtiquetasNodos { get; }
        public PasoTrazaDijkstra[] TrazaEjecucion { get; }
        public long TiempoCalculoMicrosegundos { get; }

        public ResultadoDijkstra(
            string idOrigen,
            string idDestino,
            bool esAlcanzable,
            double distanciaTotalKm,
            double tiempoTotalEstimadoMin,
            string[] rutaNodos,
            double[] vectorDistancias,
            int[] vectorPredecesores,
            string[] etiquetasNodos,
            PasoTrazaDijkstra[] trazaEjecucion,
            long tiempoCalculoMicrosegundos)
        {
            IdOrigen = idOrigen;
            IdDestino = idDestino;
            EsAlcanzable = esAlcanzable;
            DistanciaTotalKm = distanciaTotalKm;
            TiempoTotalEstimadoMin = tiempoTotalEstimadoMin;
            RutaNodos = rutaNodos;
            VectorDistancias = vectorDistancias;
            VectorPredecesores = vectorPredecesores;
            EtiquetasNodos = etiquetasNodos;
            TrazaEjecucion = trazaEjecucion;
            TiempoCalculoMicrosegundos = tiempoCalculoMicrosegundos;
        }

        public string ObtenerRutaFormateada()
        {
            if (!EsAlcanzable || RutaNodos.Length == 0)
            {
                return "Destino inalcanzable (grafo no conexo)";
            }

            return string.Join(" -> ", RutaNodos);
        }
    }
}
