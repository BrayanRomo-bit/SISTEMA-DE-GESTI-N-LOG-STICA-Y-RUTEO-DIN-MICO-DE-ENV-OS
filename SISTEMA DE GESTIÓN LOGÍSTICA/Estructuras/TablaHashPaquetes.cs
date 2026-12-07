using System;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras
{
    
    public sealed class TablaHashPaquetes : IIndiceBusquedaPaquetes, IDisposable
    {
        private const int CapacidadInicial = 16;
        private const double FactorCargaMaximo = 0.75;
        private const uint FnvOffset = 2166136261;
        private const uint FnvPrimo = 16777619;

        private sealed class NodoIndice
        {
            public PaqueteEnvio? Dato;
            public NodoIndice? Siguiente;
            public uint Hash;
        }

        private NodoIndice?[] _cubetas;
        private int _cantidad;
        private bool _disposed;

        public TablaHashPaquetes()
        {
            _cubetas = new NodoIndice?[CapacidadInicial];
        }

        
        public string NombreEstructura => "Tabla hash con encadenamiento";

       
        public int Cantidad => _cantidad;

        public void Insertar(PaqueteEnvio paquete)
        {
            ThrowIfDisposed();
            if (paquete is null) throw new ArgumentNullException(nameof(paquete));

            string guia = paquete.NumeroGuia;
            uint hash = CalcularHash(guia);

            if (BuscarNodo(guia, hash) is not null)
                throw new ArgumentException($"La guía '{guia}' ya está registrada.", nameof(paquete));

            if (_cantidad + 1 > _cubetas.Length * FactorCargaMaximo)
                Redimensionar(_cubetas.Length * 2);

            int indice = IndiceCubeta(hash, _cubetas.Length);
            _cubetas[indice] = new NodoIndice
            {
                Dato = paquete,
                Hash = hash,
                Siguiente = _cubetas[indice]
            };
            _cantidad++;
        }

        /// <summary>
        /// Busca un paquete por número de guía. Devuelve null si no existe.
        /// La salida 'comparaciones' cuenta los nodos revisados, para el contraste de rendimiento.
        /// </summary>
        public PaqueteEnvio? Buscar(string numeroGuia, out long comparaciones)
        {
            ThrowIfDisposed();
            if (numeroGuia is null) throw new ArgumentNullException(nameof(numeroGuia));

            comparaciones = 0;
            string clave = numeroGuia.Trim().ToUpperInvariant();
            if (clave.Length == 0)
            {
                return null;
            }

            uint hash = CalcularHash(clave);
            int indice = IndiceCubeta(hash, _cubetas.Length);

            for (NodoIndice? nodo = _cubetas[indice]; nodo is not null; nodo = nodo.Siguiente)
            {
                comparaciones++;
                if (nodo.Hash == hash && nodo.Dato is not null && nodo.Dato.NumeroGuia == clave)
                    return nodo.Dato;
            }

            return null;
        }

        /// <summary>
        /// Elimina el paquete con la guía indicada. Devuelve false si no existía.
        /// Desvincula el nodo y libera su referencia al paquete.
        /// </summary>
        public bool Eliminar(string numeroGuia)
        {
            ThrowIfDisposed();
            if (numeroGuia is null) throw new ArgumentNullException(nameof(numeroGuia));

            string clave = numeroGuia.Trim().ToUpperInvariant();
            if (clave.Length == 0)
            {
                return false;
            }

            uint hash = CalcularHash(clave);
            int indice = IndiceCubeta(hash, _cubetas.Length);

            NodoIndice? anterior = null;
            NodoIndice? actual = _cubetas[indice];

            while (actual is not null)
            {
                if (actual.Hash == hash && actual.Dato is not null && actual.Dato.NumeroGuia == clave)
                {
                    if (anterior is null)
                        _cubetas[indice] = actual.Siguiente;
                    else
                        anterior.Siguiente = actual.Siguiente;

                    actual.Dato = null;
                    actual.Siguiente = null;
                    _cantidad--;
                    return true;
                }

                anterior = actual;
                actual = actual.Siguiente;
            }

            return false;
        }

        public void Limpiar()
        {
            ThrowIfDisposed();
            LiberarCubetas();
            _cantidad = 0;
        }

        public void Dispose()
        {
            if (_disposed) return;

            LiberarCubetas();
            _cantidad = 0;
            _disposed = true;
        }


        private NodoIndice? BuscarNodo(string guia, uint hash)
        {
            int indice = IndiceCubeta(hash, _cubetas.Length);

            for (NodoIndice? nodo = _cubetas[indice]; nodo is not null; nodo = nodo.Siguiente)
            {
                if (nodo.Hash == hash && nodo.Dato is not null && nodo.Dato.NumeroGuia == guia)
                    return nodo;
            }

            return null;
        }

        private void Redimensionar(int nuevaCapacidad)
        {
            NodoIndice?[] nuevas = new NodoIndice?[nuevaCapacidad];


            for (int i = 0; i < _cubetas.Length; i++)
            {
                NodoIndice? nodo = _cubetas[i];
                while (nodo is not null)
                {
                    NodoIndice? siguiente = nodo.Siguiente;
                    int nuevoIndice = IndiceCubeta(nodo.Hash, nuevaCapacidad);
                    nodo.Siguiente = nuevas[nuevoIndice];
                    nuevas[nuevoIndice] = nodo;
                    nodo = siguiente;
                }
            }

            Array.Clear(_cubetas, 0, _cubetas.Length);
            _cubetas = nuevas;
        }

        private void LiberarCubetas()
        {
            for (int i = 0; i < _cubetas.Length; i++)
            {
                NodoIndice? nodo = _cubetas[i];
                while (nodo is not null)
                {
                    NodoIndice? siguiente = nodo.Siguiente;
                    nodo.Dato = null;
                    nodo.Siguiente = null;
                    nodo = siguiente;
                }
            }

            Array.Clear(_cubetas, 0, _cubetas.Length);
        }

        private static uint CalcularHash(string clave)
        {
            uint hash = FnvOffset;
            for (int i = 0; i < clave.Length; i++)
            {
                hash ^= clave[i];
                hash *= FnvPrimo;
            }
            return hash;
        }

        private static int IndiceCubeta(uint hash, int capacidad)
        {
            return (int)(hash % (uint)capacidad);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(TablaHashPaquetes));
        }
    }
}