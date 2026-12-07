using System;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    /// <summary>
    /// Pedido de un cliente: un conjunto de paquetes con un estado del ciclo de vida.
    /// Los paquetes se guardan en un arreglo dinámico propio (ArregloDinamico).
    /// El estado solo cambia por transiciones válidas (RF-15).
    /// </summary>
    public sealed class Pedido : IDisposable
    {
        private readonly ArregloDinamico<PaqueteEnvio> _paquetes;
        private bool _disposed;

        public Pedido(string idPedido, Cliente cliente, int capacidadInicial = 4)
        {
            if (string.IsNullOrWhiteSpace(idPedido))
                throw new ArgumentException("El identificador del pedido es obligatorio.", nameof(idPedido));

            IdPedido = idPedido;
            Cliente = cliente ?? throw new ArgumentNullException(nameof(cliente));
            Estado = EstadoPedido.Registrado;
            _paquetes = new ArregloDinamico<PaqueteEnvio>(capacidadInicial);
        }

        public string IdPedido { get; }
        public Cliente Cliente { get; }
        public EstadoPedido Estado { get; private set; }
        public int CantidadPaquetes => _paquetes.Cantidad;

        public void AgregarPaquete(PaqueteEnvio paquete)
        {
            ThrowIfDisposed();
            if (paquete is null) throw new ArgumentNullException(nameof(paquete));

            _paquetes.Agregar(paquete);
        }

        public PaqueteEnvio ObtenerPaquete(int indice)
        {
            ThrowIfDisposed();
            return _paquetes[indice];
        }

        /// <summary>Cambia el estado solo si la transición es válida (RF-15).</summary>
        public void CambiarEstado(EstadoPedido nuevoEstado)
        {
            ThrowIfDisposed();

            if (!TransicionesPedido.EsTransicionValida(Estado, nuevoEstado))
                throw new InvalidOperationException($"Transición no válida: {Estado} -> {nuevoEstado}.");

            Estado = nuevoEstado;
        }

        /// <summary>
        /// Restaura un estado anterior al revertir una operación de auditoría (RF-08).
        /// Un pedido entregado no se puede revertir.
        /// </summary>
        public void RevertirEstado(EstadoPedido estadoAnterior)
        {
            ThrowIfDisposed();

            if (!TransicionesPedido.EsReversible(Estado))
                throw new InvalidOperationException($"El pedido está en estado {Estado} y no se puede revertir.");

            Estado = estadoAnterior;
        }

        public void Dispose()
        {
            if (_disposed) return;

            _paquetes.Dispose();
            _disposed = true;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(Pedido));
        }
    }
}