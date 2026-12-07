namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    /// <summary>
    /// Reglas del ciclo de vida de un pedido (RF-15 del catálogo IEEE 830).
    /// Registrado → EnCola → Asignado → EnRuta → Entregado.
    /// Cualquier estado no final puede pasar a Cancelado.
    /// Entregado y Cancelado son estados finales.
    /// </summary>
    public static class TransicionesPedido
    {
        public static bool EsTransicionValida(EstadoPedido origen, EstadoPedido destino)
        {
            if (origen == destino)
            {
                return false;
            }

            switch (origen)
            {
                case EstadoPedido.Registrado:
                    return destino == EstadoPedido.EnCola || destino == EstadoPedido.Cancelado;

                case EstadoPedido.EnCola:
                    return destino == EstadoPedido.Asignado || destino == EstadoPedido.Cancelado;

                case EstadoPedido.Asignado:
                    return destino == EstadoPedido.EnRuta || destino == EstadoPedido.Cancelado;

                case EstadoPedido.EnRuta:
                    return destino == EstadoPedido.Entregado || destino == EstadoPedido.Cancelado;

                default:
                    return false;
            }
        }

        public static bool EsEstadoFinal(EstadoPedido estado) =>
            estado == EstadoPedido.Entregado || estado == EstadoPedido.Cancelado;

        /// <summary>
        /// Un pedido entregado no puede revertirse (catálogo, sección 5).
        /// </summary>
        public static bool EsReversible(EstadoPedido estadoActual) =>
            estadoActual != EstadoPedido.Entregado;
    }
}