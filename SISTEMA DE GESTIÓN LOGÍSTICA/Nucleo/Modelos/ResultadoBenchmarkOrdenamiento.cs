namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class ResultadoBenchmarkOrdenamiento
    {
        public int CantidadElementos { get; }
        public CriterioOrdenamiento Criterio { get; }
        public double TiempoRealMs { get; }
        public double TiempoCpuMs { get; }
        public long Comparaciones { get; }
        public long Intercambios { get; }
        public double ValorTeoricoNLogN { get; }
        public double MemoriaEstimadaKb { get; }
        public bool OrdenVerificado { get; }

        public ResultadoBenchmarkOrdenamiento(
            int cantidadElementos,
            CriterioOrdenamiento criterio,
            double tiempoRealMs,
            double tiempoCpuMs,
            long comparaciones,
            long intercambios,
            double valorTeoricoNLogN,
            double memoriaEstimadaKb,
            bool ordenVerificado)
        {
            CantidadElementos = cantidadElementos;
            Criterio = criterio;
            TiempoRealMs = tiempoRealMs;
            TiempoCpuMs = tiempoCpuMs;
            Comparaciones = comparaciones;
            Intercambios = intercambios;
            ValorTeoricoNLogN = valorTeoricoNLogN;
            MemoriaEstimadaKb = memoriaEstimadaKb;
            OrdenVerificado = ordenVerificado;
        }
    }
}
