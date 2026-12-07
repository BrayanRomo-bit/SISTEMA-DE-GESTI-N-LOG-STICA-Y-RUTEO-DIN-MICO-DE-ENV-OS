using System;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras
{
    /// <summary>
    /// Cola de prioridad de despacho implementada como montículo binario mínimo.
    /// Orden de despacho: Express, luego Prioritario, luego Estándar.
    /// Dentro de la misma urgencia se respeta el orden de llegada (FIFO).
    /// Complejidad: Encolar O(log n), Desencolar O(log n), VerFrente O(1), Espacio O(n).
    /// </summary>
    public sealed class ColaPrioridadDespacho : IColaPrioridadDespacho, IDisposable
    {
        private const int CapacidadInicial = 16;

        private struct Entrada
        {
            public PaqueteEnvio Paquete;
            public int Rango;        // 0 = Express, 1 = Prioritario, 2 = Estándar
            public long Secuencia;   // orden de llegada; desempata por FIFO
        }

        private Entrada[] _monticulo;
        private int _cantidad;
        private long _secuenciaSiguiente;
        private bool _disposed;

        public ColaPrioridadDespacho()
        {
            _monticulo = new Entrada[CapacidadInicial];
        }

        /// <summary>Número de paquetes en la cola.</summary>
        public int Cantidad => _cantidad;

        /// <summary>Indica si la cola no tiene paquetes.</summary>
        public bool EstaVacia => _cantidad == 0;

        /// <summary>Inserta un paquete según su nivel de urgencia. O(log n) amortizado.</summary>
        public void Encolar(PaqueteEnvio paquete)
        {
            ThrowIfDisposed();
            if (paquete is null) throw new ArgumentNullException(nameof(paquete));

            if (_cantidad == _monticulo.Length)
                Redimensionar(_monticulo.Length * 2);

            _monticulo[_cantidad] = new Entrada
            {
                Paquete = paquete,
                Rango = RangoUrgencia(paquete.Urgencia),
                Secuencia = _secuenciaSiguiente++
            };

            FlotarDesde(_cantidad);
            _cantidad++;
        }

        /// <summary>Extrae el paquete de mayor prioridad. O(log n).</summary>
        public PaqueteEnvio Desencolar()
        {
            ThrowIfDisposed();
            if (EstaVacia)
                throw new InvalidOperationException("La cola de despacho está vacía.");

            PaqueteEnvio resultado = _monticulo[0].Paquete;

            _cantidad--;
            if (_cantidad > 0)
            {
                _monticulo[0] = _monticulo[_cantidad];
                HundirDesde(0);
            }

            // Libera la referencia del último slot para que el GC pueda recuperar el paquete.
            _monticulo[_cantidad] = default;

            if (_monticulo.Length > CapacidadInicial && _cantidad <= _monticulo.Length / 4)
                Redimensionar(Math.Max(CapacidadInicial, _monticulo.Length / 2));

            return resultado;
        }

        /// <summary>Devuelve el paquete de mayor prioridad sin extraerlo. O(1).</summary>
        public PaqueteEnvio VerFrente()
        {
            ThrowIfDisposed();
            if (EstaVacia)
                throw new InvalidOperationException("La cola de despacho está vacía.");

            return _monticulo[0].Paquete;
        }

        /// <summary>
        /// Devuelve los paquetes pendientes en orden de despacho sin modificar la cola.
        /// Trabaja sobre una copia temporal. O(n log n).
        /// </summary>
        public PaqueteEnvio[] ObtenerElementosPendientes()
        {
            ThrowIfDisposed();

            using ColaPrioridadDespacho copia = new ColaPrioridadDespacho();
            copia._monticulo = new Entrada[Math.Max(CapacidadInicial, _cantidad)];
            for (int i = 0; i < _cantidad; i++)
                copia._monticulo[i] = _monticulo[i];
            copia._cantidad = _cantidad;
            copia._secuenciaSiguiente = _secuenciaSiguiente;

            PaqueteEnvio[] ordenados = new PaqueteEnvio[_cantidad];
            for (int i = 0; i < ordenados.Length; i++)
                ordenados[i] = copia.Desencolar();

            return ordenados;
        }

        /// <summary>Vacía la cola y libera todas las referencias a los paquetes.</summary>
        public void Limpiar()
        {
            ThrowIfDisposed();
            Array.Clear(_monticulo, 0, _monticulo.Length);
            _cantidad = 0;
        }

        /// <summary>Libera los recursos de la cola. Después de Dispose la cola no se puede usar.</summary>
        public void Dispose()
        {
            if (_disposed) return;

            Array.Clear(_monticulo, 0, _monticulo.Length);
            _cantidad = 0;
            _disposed = true;
        }

        // ---------- Operaciones internas del montículo ----------

        private bool EsPrioritarioSobre(int indiceA, int indiceB)
        {
            Entrada a = _monticulo[indiceA];
            Entrada b = _monticulo[indiceB];

            if (a.Rango != b.Rango)
                return a.Rango < b.Rango;

            return a.Secuencia < b.Secuencia;
        }

        private void Intercambiar(int i, int j)
        {
            Entrada temporal = _monticulo[i];
            _monticulo[i] = _monticulo[j];
            _monticulo[j] = temporal;
        }

        private void FlotarDesde(int indice)
        {
            while (indice > 0)
            {
                int padre = (indice - 1) / 2;
                if (!EsPrioritarioSobre(indice, padre))
                    break;

                Intercambiar(indice, padre);
                indice = padre;
            }
        }

        private void HundirDesde(int indice)
        {
            while (true)
            {
                int izquierdo = 2 * indice + 1;
                int derecho = izquierdo + 1;
                int mejor = indice;

                if (izquierdo < _cantidad && EsPrioritarioSobre(izquierdo, mejor))
                    mejor = izquierdo;

                if (derecho < _cantidad && EsPrioritarioSobre(derecho, mejor))
                    mejor = derecho;

                if (mejor == indice)
                    return;

                Intercambiar(indice, mejor);
                indice = mejor;
            }
        }

        private void Redimensionar(int nuevaCapacidad)
        {
            Entrada[] nuevo = new Entrada[nuevaCapacidad];
            for (int i = 0; i < _cantidad; i++)
                nuevo[i] = _monticulo[i];

            Array.Clear(_monticulo, 0, _monticulo.Length);
            _monticulo = nuevo;
        }

        private static int RangoUrgencia(NivelUrgencia nivel)
        {
            switch (nivel)
            {
                case NivelUrgencia.Express: return 0;
                case NivelUrgencia.Prioritario: return 1;
                case NivelUrgencia.Estandar: return 2;
                default:
                    throw new ArgumentOutOfRangeException(nameof(nivel), nivel, "Nivel de urgencia no soportado.");
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(ColaPrioridadDespacho));
        }
    }
}
