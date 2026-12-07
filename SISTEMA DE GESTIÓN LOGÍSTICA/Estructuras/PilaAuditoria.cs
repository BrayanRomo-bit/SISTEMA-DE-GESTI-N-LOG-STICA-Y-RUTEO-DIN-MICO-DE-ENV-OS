using System;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras
{
    /// <summary>
    /// Pila de auditoría con nodos enlazados propios (LIFO).
    /// Registrar, Deshacer y VerCima son O(1); ObtenerHistorial es O(n). Espacio O(n).
    /// Al desapilar se desvinculan las referencias del nodo para evitar retención de memoria.
    /// </summary>
    public sealed class PilaAuditoria : IPilaAuditoria
    {
        private sealed class NodoPila
        {
            public RegistroAuditoria? Dato;
            public NodoPila? Siguiente;
        }

        private NodoPila? _cima;
        private int _cantidad;
        private bool _disposed;

        /// <summary>Número de registros en la pila.</summary>
        public int Cantidad => _cantidad;

        /// <summary>Indica si la pila no tiene registros.</summary>
        public bool EstaVacia => _cantidad == 0;

        /// <summary>Apila un registro de auditoría. O(1).</summary>
        public void Registrar(RegistroAuditoria registro)
        {
            ThrowIfDisposed();
            if (registro is null) throw new ArgumentNullException(nameof(registro));

            _cima = new NodoPila { Dato = registro, Siguiente = _cima };
            _cantidad++;
        }

        /// <summary>Retira y devuelve el registro más reciente. O(1).</summary>
        public RegistroAuditoria Deshacer()
        {
            ThrowIfDisposed();
            if (_cima is null)
                throw new InvalidOperationException("No hay operaciones de auditoría que revertir.");

            NodoPila nodo = _cima;
            RegistroAuditoria dato = nodo.Dato
                ?? throw new InvalidOperationException("Nodo de auditoría sin registro.");

            _cima = nodo.Siguiente;
            nodo.Dato = null;
            nodo.Siguiente = null;
            _cantidad--;

            return dato;
        }

        /// <summary>Devuelve el registro más reciente sin retirarlo. O(1).</summary>
        public RegistroAuditoria VerCima()
        {
            ThrowIfDisposed();
            if (_cima is null)
                throw new InvalidOperationException("La pila de auditoría está vacía.");

            return _cima.Dato
                ?? throw new InvalidOperationException("Nodo de auditoría sin registro.");
        }

        /// <summary>Devuelve todos los registros, del más reciente al más antiguo, sin retirarlos. O(n).</summary>
        public RegistroAuditoria[] ObtenerHistorial()
        {
            ThrowIfDisposed();

            RegistroAuditoria[] historial = new RegistroAuditoria[_cantidad];
            int i = 0;

            for (NodoPila? nodo = _cima; nodo is not null; nodo = nodo.Siguiente)
            {
                historial[i++] = nodo.Dato
                    ?? throw new InvalidOperationException("Nodo de auditoría sin registro.");
            }

            return historial;
        }

        /// <summary>Desvincula todos los nodos sin marcar la pila como eliminada.</summary>
        public void Limpiar()
        {
            ThrowIfDisposed();
            LiberarNodos();
        }

        /// <summary>Desvincula todos los nodos y libera los registros.</summary>
        public void Dispose()
        {
            if (_disposed) return;

            LiberarNodos();
            _disposed = true;
        }

        private void LiberarNodos()
        {
            NodoPila? actual = _cima;
            while (actual is not null)
            {
                NodoPila? siguiente = actual.Siguiente;
                actual.Dato = null;
                actual.Siguiente = null;
                actual = siguiente;
            }

            _cima = null;
            _cantidad = 0;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(PilaAuditoria));
        }
    }
}
