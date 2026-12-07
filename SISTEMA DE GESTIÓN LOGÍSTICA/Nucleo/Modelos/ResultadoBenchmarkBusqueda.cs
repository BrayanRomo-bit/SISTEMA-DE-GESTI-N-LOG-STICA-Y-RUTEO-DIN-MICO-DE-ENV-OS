namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class ResultadoBenchmarkBusqueda
    {
        public int CantidadElementos { get; }
        public int CantidadConsultas { get; }
        public string MetodoComparado { get; }
        public double TiempoSecuencialMs { get; }
        public double TiempoIndexadoMs { get; }
        public long ComparacionesSecuencial { get; }
        public long ComparacionesIndexado { get; }
        public double FactorAceleracion { get; }

        public ResultadoBenchmarkBusqueda(
            int cantidadElementos,
            int cantidadConsultas,
            string metodoComparado,
            double tiempoSecuencialMs,
            double tiempoIndexadoMs,
            long comparacionesSecuencial,
            long comparacionesIndexado,
            double factorAceleracion)
        {
            CantidadElementos = cantidadElementos;
            CantidadConsultas = cantidadConsultas;
            MetodoComparado = metodoComparado;
            TiempoSecuencialMs = tiempoSecuencialMs;
            TiempoIndexadoMs = tiempoIndexadoMs;
            ComparacionesSecuencial = comparacionesSecuencial;
            ComparacionesIndexado = comparacionesIndexado;
            FactorAceleracion = factorAceleracion;
        }
    }
}
