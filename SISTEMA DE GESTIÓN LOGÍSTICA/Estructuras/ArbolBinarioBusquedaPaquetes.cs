using System;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras
{
    /// <summary>
    /// Árbol Binario de Búsqueda (ABB) auto-balanceado (AVL) para indexación de paquetes por número de guía.
    /// Implementado desde cero con nodos enlazados propios sin colecciones de caja negra.
    /// Complejidad: Insertar, Buscar y Eliminar en O(log n) garantizado; RecorridoInOrden en O(n); Espacio O(n).
    /// </summary>
    public sealed class ArbolBinarioBusquedaPaquetes : IIndiceBusquedaPaquetes, IDisposable
    {
        private sealed class NodoAbb
        {
            public PaqueteEnvio? Dato;
            public NodoAbb? Izquierdo;
            public NodoAbb? Derecho;
            public int Altura = 1;
        }

        private NodoAbb? _raiz;
        private int _cantidad;
        private bool _disposed;

        /// <summary>Nombre descriptivo de la estructura para reportes y benchmarks.</summary>
        public string NombreEstructura => "Árbol binario de búsqueda (ABB)";

        /// <summary>Cantidad de paquetes indexados en el árbol.</summary>
        public int Cantidad => _cantidad;

        /// <summary>Altura actual del árbol (0 si está vacío).</summary>
        public int Altura => AlturaDe(_raiz);

        /// <summary>Inserta un paquete manteniendo el orden por Número de Guía y el balance AVL. O(log n).</summary>
        public void Insertar(PaqueteEnvio paquete)
        {
            ThrowIfDisposed();
            if (paquete is null) throw new ArgumentNullException(nameof(paquete));

            _raiz = InsertarRecursivo(_raiz, paquete);
            _cantidad++;
        }

        /// <summary>
        /// Busca un paquete por número de guía de forma iterativa. O(log n).
        /// La salida 'comparaciones' cuenta los nodos visitados durante la búsqueda.
        /// </summary>
        public PaqueteEnvio? Buscar(string numeroGuia, out long comparaciones)
        {
            ThrowIfDisposed();
            if (numeroGuia is null) throw new ArgumentNullException(nameof(numeroGuia));

            comparaciones = 0;
            string objetivo = numeroGuia.Trim().ToUpperInvariant();
            if (objetivo.Length == 0)
            {
                return null;
            }

            NodoAbb? actual = _raiz;
            while (actual is not null)
            {
                comparaciones++;
                PaqueteEnvio dato = actual.Dato!;
                int cmp = string.CompareOrdinal(objetivo, dato.NumeroGuia);
                if (cmp == 0)
                {
                    return dato;
                }

                actual = cmp < 0 ? actual.Izquierdo : actual.Derecho;
            }

            return null;
        }

        /// <summary>Elimina el paquete con la guía indicada, reequilibra el árbol y desvincula el nodo. O(log n).</summary>
        public bool Eliminar(string numeroGuia)
        {
            ThrowIfDisposed();
            if (numeroGuia is null) throw new ArgumentNullException(nameof(numeroGuia));

            string objetivo = numeroGuia.Trim().ToUpperInvariant();
            if (objetivo.Length == 0)
            {
                return false;
            }

            bool eliminado = false;
            _raiz = EliminarRecursivo(_raiz, objetivo, ref eliminado);
            if (eliminado)
            {
                _cantidad--;
            }

            return eliminado;
        }

        /// <summary>Devuelve todos los paquetes ordenados ascendentemente por Número de Guía (In-Orden). O(n).</summary>
        public PaqueteEnvio[] RecorridoInOrden()
        {
            ThrowIfDisposed();
            if (_cantidad == 0)
            {
                return Array.Empty<PaqueteEnvio>();
            }

            using ArregloDinamico<PaqueteEnvio> resultado = new ArregloDinamico<PaqueteEnvio>(_cantidad);
            RecorrerInOrden(_raiz, resultado);
            return resultado.CopiarAArreglo();
        }

        /// <summary>Vacía el árbol y desvincula todas las referencias de sus nodos.</summary>
        public void Limpiar()
        {
            ThrowIfDisposed();
            LiberarArbol();
            _cantidad = 0;
        }

        /// <summary>Libera todos los nodos y referencias del árbol.</summary>
        public void Dispose()
        {
            if (_disposed) return;

            LiberarArbol();
            _cantidad = 0;
            _disposed = true;
        }

        // ---------- Operaciones internas del ABB / AVL ----------

        private static NodoAbb InsertarRecursivo(NodoAbb? nodo, PaqueteEnvio paquete)
        {
            if (nodo is null)
            {
                return new NodoAbb { Dato = paquete, Altura = 1 };
            }

            int cmp = string.CompareOrdinal(paquete.NumeroGuia, nodo.Dato!.NumeroGuia);
            if (cmp == 0)
            {
                throw new ArgumentException($"La guía '{paquete.NumeroGuia}' ya está registrada.", nameof(paquete));
            }

            if (cmp < 0)
            {
                nodo.Izquierdo = InsertarRecursivo(nodo.Izquierdo, paquete);
            }
            else
            {
                nodo.Derecho = InsertarRecursivo(nodo.Derecho, paquete);
            }

            return Balancear(nodo);
        }

        private static NodoAbb? EliminarRecursivo(NodoAbb? nodo, string objetivo, ref bool eliminado)
        {
            if (nodo is null)
            {
                return null;
            }

            int cmp = string.CompareOrdinal(objetivo, nodo.Dato!.NumeroGuia);
            if (cmp < 0)
            {
                nodo.Izquierdo = EliminarRecursivo(nodo.Izquierdo, objetivo, ref eliminado);
            }
            else if (cmp > 0)
            {
                nodo.Derecho = EliminarRecursivo(nodo.Derecho, objetivo, ref eliminado);
            }
            else
            {
                eliminado = true;

                if (nodo.Izquierdo is null || nodo.Derecho is null)
                {
                    NodoAbb? reemplazo = nodo.Izquierdo ?? nodo.Derecho;
                    nodo.Dato = null;
                    nodo.Izquierdo = null;
                    nodo.Derecho = null;
                    return reemplazo;
                }

                NodoAbb sucesor = ObtenerMinimo(nodo.Derecho);
                nodo.Dato = sucesor.Dato;
                bool dummy = false;
                nodo.Derecho = EliminarRecursivo(nodo.Derecho, sucesor.Dato!.NumeroGuia, ref dummy);
            }

            return Balancear(nodo);
        }

        private static NodoAbb ObtenerMinimo(NodoAbb nodo)
        {
            NodoAbb actual = nodo;
            while (actual.Izquierdo is not null)
            {
                actual = actual.Izquierdo;
            }

            return actual;
        }

        private static int AlturaDe(NodoAbb? nodo) => nodo is null ? 0 : nodo.Altura;

        private static int FactorBalance(NodoAbb nodo) => AlturaDe(nodo.Izquierdo) - AlturaDe(nodo.Derecho);

        private static void ActualizarAltura(NodoAbb nodo)
        {
            int izq = AlturaDe(nodo.Izquierdo);
            int der = AlturaDe(nodo.Derecho);
            nodo.Altura = (izq > der ? izq : der) + 1;
        }

        private static NodoAbb Balancear(NodoAbb nodo)
        {
            ActualizarAltura(nodo);
            int balance = FactorBalance(nodo);

            if (balance > 1)
            {
                if (FactorBalance(nodo.Izquierdo!) < 0)
                {
                    nodo.Izquierdo = RotarIzquierda(nodo.Izquierdo!);
                }

                return RotarDerecha(nodo);
            }

            if (balance < -1)
            {
                if (FactorBalance(nodo.Derecho!) > 0)
                {
                    nodo.Derecho = RotarDerecha(nodo.Derecho!);
                }

                return RotarIzquierda(nodo);
            }

            return nodo;
        }

        private static NodoAbb RotarDerecha(NodoAbb y)
        {
            NodoAbb x = y.Izquierdo!;
            NodoAbb? t2 = x.Derecho;

            x.Derecho = y;
            y.Izquierdo = t2;

            ActualizarAltura(y);
            ActualizarAltura(x);
            return x;
        }

        private static NodoAbb RotarIzquierda(NodoAbb x)
        {
            NodoAbb y = x.Derecho!;
            NodoAbb? t2 = y.Izquierdo;

            y.Izquierdo = x;
            x.Derecho = t2;

            ActualizarAltura(x);
            ActualizarAltura(y);
            return y;
        }

        private static void RecorrerInOrden(NodoAbb? nodo, ArregloDinamico<PaqueteEnvio> acumulador)
        {
            if (nodo is null) return;

            RecorrerInOrden(nodo.Izquierdo, acumulador);
            if (nodo.Dato is not null)
            {
                acumulador.Agregar(nodo.Dato);
            }
            RecorrerInOrden(nodo.Derecho, acumulador);
        }

        private void LiberarArbol()
        {
            if (_raiz is null) return;

            using ArregloDinamico<NodoAbb> pendientes = new ArregloDinamico<NodoAbb>(Math.Max(16, _cantidad));
            pendientes.Agregar(_raiz);

            while (!pendientes.EstaVacio)
            {
                int ultimo = pendientes.Cantidad - 1;
                NodoAbb nodo = pendientes[ultimo];
                pendientes.EliminarEn(ultimo);

                if (nodo.Izquierdo is not null) pendientes.Agregar(nodo.Izquierdo);
                if (nodo.Derecho is not null) pendientes.Agregar(nodo.Derecho);

                nodo.Dato = null;
                nodo.Izquierdo = null;
                nodo.Derecho = null;
            }

            _raiz = null;
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(ArbolBinarioBusquedaPaquetes));
        }
    }
}
