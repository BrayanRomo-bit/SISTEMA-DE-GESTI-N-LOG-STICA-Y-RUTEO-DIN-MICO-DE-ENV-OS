using System;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras
{
    /// <summary>
    /// Representa una posición ocupada dentro del almacén para consultas y visualización.
    /// </summary>
    public sealed class OcupacionAlmacen
    {
        public OcupacionAlmacen(UbicacionAlmacen ubicacion, PaqueteEnvio paquete, DateTime instanteRecepcionUtc)
        {
            Ubicacion = ubicacion ?? throw new ArgumentNullException(nameof(ubicacion));
            Paquete = paquete ?? throw new ArgumentNullException(nameof(paquete));
            InstanteRecepcionUtc = instanteRecepcionUtc;
        }

        public UbicacionAlmacen Ubicacion { get; }
        public PaqueteEnvio Paquete { get; }
        public DateTime InstanteRecepcionUtc { get; }
    }

    /// <summary>
    /// Inventario del almacén (RF-19 a RF-22). El almacén es una malla fija de
    /// zonas × pasillos × niveles. Cada posición guarda el paquete y su hora de recepción.
    /// Asignar, consultar por guía y liberar recorren la malla: O(N), donde N es la capacidad.
    /// Consultar el contenido de una ubicación concreta es O(1).
    /// </summary>
    public sealed class InventarioAlmacen : IDisposable
    {
        private sealed class Ocupacion
        {
            public Ocupacion(PaqueteEnvio paquete, DateTime instanteRecepcionUtc)
            {
                Paquete = paquete;
                InstanteRecepcionUtc = instanteRecepcionUtc;
            }

            public PaqueteEnvio Paquete { get; }
            public DateTime InstanteRecepcionUtc { get; }
        }

        private readonly int _zonas;
        private readonly int _pasillos;
        private readonly int _niveles;
        private readonly Ocupacion?[] _posiciones;
        private bool _disposed;

        public InventarioAlmacen(int zonas, int pasillos, int niveles)
        {
            if (zonas < 1 || zonas > 26)
                throw new ArgumentOutOfRangeException(nameof(zonas), zonas, "Las zonas deben estar entre 1 y 26 (letras A a Z).");

            if (pasillos < 1 || pasillos > 99)
                throw new ArgumentOutOfRangeException(nameof(pasillos), pasillos, "Los pasillos deben estar entre 1 y 99.");

            if (niveles < 1 || niveles > 9)
                throw new ArgumentOutOfRangeException(nameof(niveles), niveles, "Los niveles deben estar entre 1 y 9.");

            _zonas = zonas;
            _pasillos = pasillos;
            _niveles = niveles;
            _posiciones = new Ocupacion?[zonas * pasillos * niveles];
        }

        public int Zonas => _zonas;
        public int Pasillos => _pasillos;
        public int Niveles => _niveles;
        public int Capacidad => _posiciones.Length;
        public int Ocupadas { get; private set; }
        public int Libres => Capacidad - Ocupadas;

        public bool Contiene(string numeroGuia)
        {
            ThrowIfDisposed();
            return BuscarPosicion(numeroGuia) >= 0;
        }

        /// <summary>RF-19: asigna la primera ubicación libre y registra la recepción.</summary>
        public UbicacionAlmacen Recibir(PaqueteEnvio paquete, DateTime? instanteUtc = null)
        {
            ThrowIfDisposed();
            if (paquete is null) throw new ArgumentNullException(nameof(paquete));

            if (BuscarPosicion(paquete.NumeroGuia) >= 0)
                throw new ArgumentException($"La guía '{paquete.NumeroGuia}' ya está en el almacén.", nameof(paquete));

            int posicion = PrimeraLibre();
            if (posicion < 0)
                throw new InvalidOperationException("No hay ubicación libre en el almacén.");

            _posiciones[posicion] = new Ocupacion(paquete, instanteUtc ?? DateTime.UtcNow);
            Ocupadas++;
            return UbicacionDesdePosicion(posicion);
        }

        /// <summary>RF-20: ubicación de un paquete por su guía, o null si no está en el almacén.</summary>
        public UbicacionAlmacen? ObtenerUbicacion(string numeroGuia)
        {
            ThrowIfDisposed();
            int posicion = BuscarPosicion(numeroGuia);
            return posicion < 0 ? null : UbicacionDesdePosicion(posicion);
        }

        /// <summary>RF-20: qué hay en una ubicación. Devuelve la guía o "Libre".</summary>
        public string ContenidoDe(UbicacionAlmacen ubicacion)
        {
            ThrowIfDisposed();
            int posicion = PosicionDesde(ubicacion);
            Ocupacion? ocupacion = _posiciones[posicion];
            return ocupacion is null ? "Libre" : ocupacion.Paquete.NumeroGuia;
        }

        /// <summary>Devuelve todas las ubicaciones actualmente ocupadas en el almacén.</summary>
        public OcupacionAlmacen[] ObtenerOcupaciones()
        {
            ThrowIfDisposed();
            using ArregloDinamico<OcupacionAlmacen> lista = new ArregloDinamico<OcupacionAlmacen>(Math.Max(8, Ocupadas));

            for (int i = 0; i < _posiciones.Length; i++)
            {
                Ocupacion? ocupacion = _posiciones[i];
                if (ocupacion is not null)
                {
                    lista.Agregar(new OcupacionAlmacen(
                        UbicacionDesdePosicion(i),
                        ocupacion.Paquete,
                        ocupacion.InstanteRecepcionUtc));
                }
            }

            return lista.CopiarAArreglo();
        }

        /// <summary>
        /// RF-21: libera la ubicación cuando el paquete sale a asignación de carga.
        /// Si se pasa una pila de auditoría, registra la salida (RF-07).
        /// Devuelve false si la guía no estaba en el almacén.
        /// </summary>
        public bool RegistrarSalida(string numeroGuia, IPilaAuditoria? pilaAuditoria = null)
        {
            ThrowIfDisposed();
            int posicion = BuscarPosicion(numeroGuia);
            if (posicion < 0) return false;

            _posiciones[posicion] = null;
            Ocupadas--;

            pilaAuditoria?.Registrar(new RegistroAuditoria(
                TipoOperacionAuditoria.CambioEstado,
                numeroGuia,
                EstadoPedido.EnCola,
                EstadoPedido.Asignado,
                "Salida de almacén"));

            return true;
        }

        /// <summary>RF-22: guías con más tiempo en el almacén que el umbral, respecto a 'ahoraUtc'.</summary>
        public string[] PaquetesConAntiguedadMayorA(TimeSpan umbral, DateTime ahoraUtc)
        {
            ThrowIfDisposed();
            using ArregloDinamico<string> vencidos = new ArregloDinamico<string>(8);

            for (int i = 0; i < _posiciones.Length; i++)
            {
                Ocupacion? ocupacion = _posiciones[i];
                if (ocupacion is not null && ahoraUtc - ocupacion.InstanteRecepcionUtc > umbral)
                    vencidos.Agregar(ocupacion.Paquete.NumeroGuia);
            }

            return vencidos.CopiarAArreglo();
        }

        /// <summary>Vacía todas las posiciones del almacén y libera las referencias a los paquetes.</summary>
        public void Limpiar()
        {
            ThrowIfDisposed();
            Array.Clear(_posiciones, 0, _posiciones.Length);
            Ocupadas = 0;
        }

        /// <summary>Libera las referencias del almacén. Después de Dispose no se puede utilizar.</summary>
        public void Dispose()
        {
            if (_disposed) return;

            Array.Clear(_posiciones, 0, _posiciones.Length);
            Ocupadas = 0;
            _disposed = true;
        }

        // ---------- Operaciones internas ----------

        private int PrimeraLibre()
        {
            for (int i = 0; i < _posiciones.Length; i++)
            {
                if (_posiciones[i] is null)
                    return i;
            }
            return -1;
        }

        private int BuscarPosicion(string numeroGuia)
        {
            if (numeroGuia is null) throw new ArgumentNullException(nameof(numeroGuia));

            for (int i = 0; i < _posiciones.Length; i++)
            {
                Ocupacion? ocupacion = _posiciones[i];
                if (ocupacion is not null && string.Equals(ocupacion.Paquete.NumeroGuia, numeroGuia.Trim(), StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }

        private UbicacionAlmacen UbicacionDesdePosicion(int posicion)
        {
            int nivel = posicion % _niveles;
            int resto = posicion / _niveles;
            int pasillo = resto % _pasillos;
            int zona = resto / _pasillos;

            return new UbicacionAlmacen((char)('A' + zona), pasillo + 1, nivel + 1);
        }

        private int PosicionDesde(UbicacionAlmacen ubicacion)
        {
            if (ubicacion is null) throw new ArgumentNullException(nameof(ubicacion));

            int zona = ubicacion.Zona - 'A';
            if (zona < 0 || zona >= _zonas || ubicacion.Pasillo < 1 || ubicacion.Pasillo > _pasillos || ubicacion.Nivel < 1 || ubicacion.Nivel > _niveles)
                throw new ArgumentOutOfRangeException(nameof(ubicacion), ubicacion, "La ubicación no existe en este almacén.");

            return ((zona * _pasillos) + (ubicacion.Pasillo - 1)) * _niveles + (ubicacion.Nivel - 1);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(InventarioAlmacen));
        }
    }
}
