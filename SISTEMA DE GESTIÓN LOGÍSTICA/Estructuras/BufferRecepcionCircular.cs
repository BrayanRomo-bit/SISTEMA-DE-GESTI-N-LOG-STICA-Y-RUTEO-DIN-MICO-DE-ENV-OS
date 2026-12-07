using System;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras
{
    /// <summary>
    /// Buffer de recepción estático: arreglo circular de capacidad fija.
    /// La memoria se reserva una sola vez al crear el buffer, así que el consumo es
    /// predecible y no crece durante la operación. Recibir y extraer son O(1).
    /// Cuando el buffer está lleno, Recibir devuelve false: el llamador debe esperar o
    /// vaciar el buffer (control de flujo), en lugar de crecer sin límite.
    /// </summary>
    public sealed class BufferRecepcionCircular : IDisposable
    {
        private readonly PaqueteEnvio?[] _ranuras;
        private int _cabeza;
        private int _cantidad;
        private bool _disposed;

        public BufferRecepcionCircular(int capacidad)
        {
            if (capacidad <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacidad), capacidad, "La capacidad debe ser mayor que cero.");

            _ranuras = new PaqueteEnvio?[capacidad];
        }

        public int Capacidad => _ranuras.Length;
        public int Cantidad => _cantidad;
        public bool EstaVacio => _cantidad == 0;
        public bool EstaLleno => _cantidad == _ranuras.Length;

        /// <summary>Recibe un paquete. Devuelve false si el buffer está lleno. O(1).</summary>
        public bool Recibir(PaqueteEnvio paquete)
        {
            ThrowIfDisposed();
            if (paquete is null) throw new ArgumentNullException(nameof(paquete));

            if (EstaLleno)
                return false;

            int posicion = (_cabeza + _cantidad) % _ranuras.Length;
            _ranuras[posicion] = paquete;
            _cantidad++;
            return true;
        }

        /// <summary>Extrae el paquete más antiguo (FIFO). O(1).</summary>
        public PaqueteEnvio Extraer()
        {
            ThrowIfDisposed();
            if (EstaVacio)
                throw new InvalidOperationException("El buffer de recepción está vacío.");

            PaqueteEnvio paquete = _ranuras[_cabeza]!;
            _ranuras[_cabeza] = null;
            _cabeza = (_cabeza + 1) % _ranuras.Length;
            _cantidad--;
            return paquete;
        }

        /// <summary>Devuelve los paquetes en el buffer en orden FIFO sin extraerlos. O(n).</summary>
        public PaqueteEnvio[] ObtenerElementos()
        {
            ThrowIfDisposed();
            PaqueteEnvio[] elementos = new PaqueteEnvio[_cantidad];
            for (int i = 0; i < _cantidad; i++)
            {
                int posicion = (_cabeza + i) % _ranuras.Length;
                elementos[i] = _ranuras[posicion]!;
            }
            return elementos;
        }

        /// <summary>Vacía el buffer y libera las referencias a paquetes.</summary>
        public void Limpiar()
        {
            ThrowIfDisposed();
            Array.Clear(_ranuras, 0, _ranuras.Length);
            _cabeza = 0;
            _cantidad = 0;
        }

        public void Dispose()
        {
            if (_disposed) return;

            Array.Clear(_ranuras, 0, _ranuras.Length);
            _cabeza = 0;
            _cantidad = 0;
            _disposed = true;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(BufferRecepcionCircular));
        }
    }
}