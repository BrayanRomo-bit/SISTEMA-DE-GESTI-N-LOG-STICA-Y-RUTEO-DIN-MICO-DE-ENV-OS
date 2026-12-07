namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class AristaVial
    {
        public string IdOrigen { get; }
        public string IdDestino { get; }
        public double DistanciaKm { get; private set; }
        public double TiempoEstimadoMin { get; private set; }
        public double CostoPeaje { get; private set; }

        public AristaVial(string idOrigen, string idDestino, double distanciaKm, double tiempoEstimadoMin = 0, double costoPeaje = 0)
        {
            if (string.IsNullOrWhiteSpace(idOrigen))
            {
                throw new ArgumentException("El nodo origen es obligatorio.", nameof(idOrigen));
            }
            if (string.IsNullOrWhiteSpace(idDestino))
            {
                throw new ArgumentException("El nodo destino es obligatorio.", nameof(idDestino));
            }
            if (string.Equals(idOrigen.Trim(), idDestino.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("No se permiten lazos hacia el mismo nodo.");
            }
            if (distanciaKm <= 0 || double.IsNaN(distanciaKm) || double.IsInfinity(distanciaKm))
            {
                throw new ArgumentOutOfRangeException(nameof(distanciaKm), "La distancia debe ser un numero positivo.");
            }
            if (tiempoEstimadoMin < 0 || double.IsNaN(tiempoEstimadoMin) || double.IsInfinity(tiempoEstimadoMin))
            {
                throw new ArgumentOutOfRangeException(nameof(tiempoEstimadoMin), "El tiempo estimado no puede ser negativo.");
            }
            if (costoPeaje < 0 || double.IsNaN(costoPeaje) || double.IsInfinity(costoPeaje))
            {
                throw new ArgumentOutOfRangeException(nameof(costoPeaje), "El costo de peaje no puede ser negativo.");
            }

            IdOrigen = idOrigen.Trim().ToUpperInvariant();
            IdDestino = idDestino.Trim().ToUpperInvariant();
            DistanciaKm = distanciaKm;
            TiempoEstimadoMin = tiempoEstimadoMin > 0 ? tiempoEstimadoMin : Math.Round(distanciaKm * 1.15, 1);
            CostoPeaje = costoPeaje;
        }

        public double PesoCompuesto => DistanciaKm;

        public void ActualizarPeso(double nuevaDistanciaKm, double nuevoTiempoMin, double nuevoPeaje)
        {
            if (nuevaDistanciaKm <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(nuevaDistanciaKm), "La distancia debe ser positiva.");
            }
            if (nuevoTiempoMin < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(nuevoTiempoMin), "El tiempo no puede ser negativo.");
            }
            if (nuevoPeaje < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(nuevoPeaje), "El peaje no puede ser negativo.");
            }

            DistanciaKm = nuevaDistanciaKm;
            TiempoEstimadoMin = nuevoTiempoMin;
            CostoPeaje = nuevoPeaje;
        }

        public override string ToString()
        {
            return $"{IdOrigen} -> {IdDestino} ({DistanciaKm:F1} km)";
        }
    }
}
