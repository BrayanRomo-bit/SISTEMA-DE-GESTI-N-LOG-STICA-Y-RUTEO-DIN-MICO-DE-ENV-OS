using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras
{
    public sealed class GrafoPonderadoLogistico : IGrafoPonderado
    {
        private readonly ArregloDinamico<NodoDistribucion> _nodos;
        private readonly ArregloDinamico<ListaDinamicaEnlazada<AristaVial>> _listasAdyacencia;
        private int _cantidadAristas;
        private bool _liberado;

        public int CantidadNodos => _nodos.Cantidad;
        public int CantidadAristas => _cantidadAristas;

        public GrafoPonderadoLogistico()
        {
            _nodos = new ArregloDinamico<NodoDistribucion>(16);
            _listasAdyacencia = new ArregloDinamico<ListaDinamicaEnlazada<AristaVial>>(16);
            _cantidadAristas = 0;
        }

        public void AgregarNodo(NodoDistribucion nodo)
        {
            ValidarNoLiberado();
            if (nodo == null)
            {
                throw new ArgumentNullException(nameof(nodo));
            }

            if (ObtenerIndiceNodo(nodo.Id) != -1)
            {
                throw new InvalidOperationException($"Ya existe un nodo con el identificador '{nodo.Id}'.");
            }

            _nodos.Agregar(nodo);
            _listasAdyacencia.Agregar(new ListaDinamicaEnlazada<AristaVial>());
        }

        public bool EliminarNodo(string idNodo)
        {
            ValidarNoLiberado();
            int indice = ObtenerIndiceNodo(idNodo);
            if (indice == -1)
            {
                return false;
            }

            string idNormalizado = _nodos[indice].Id;
            _cantidadAristas -= _listasAdyacencia[indice].Cantidad;
            _listasAdyacencia[indice].Dispose();
            _listasAdyacencia.EliminarEn(indice);
            _nodos.EliminarEn(indice);

            for (int i = 0; i < _listasAdyacencia.Cantidad; i++)
            {
                int eliminadas = _listasAdyacencia[i].EliminarTodosLosQueCumplan(
                    arista => string.Equals(arista.IdDestino, idNormalizado, StringComparison.OrdinalIgnoreCase));
                _cantidadAristas -= eliminadas;
            }

            return true;
        }

        public void AgregarArista(AristaVial arista, bool esBidireccional = true)
        {
            ValidarNoLiberado();
            if (arista == null)
            {
                throw new ArgumentNullException(nameof(arista));
            }

            int indiceOrigen = ObtenerIndiceNodo(arista.IdOrigen);
            int indiceDestino = ObtenerIndiceNodo(arista.IdDestino);

            if (indiceOrigen == -1)
            {
                throw new KeyNotFoundException($"El nodo origen '{arista.IdOrigen}' no existe en el grafo.");
            }
            if (indiceDestino == -1)
            {
                throw new KeyNotFoundException($"El nodo destino '{arista.IdDestino}' no existe en el grafo.");
            }

            InsertarOActualizarAristaDirigida(indiceOrigen, arista);

            if (esBidireccional)
            {
                AristaVial inversa = new AristaVial(
                    arista.IdDestino,
                    arista.IdOrigen,
                    arista.DistanciaKm,
                    arista.TiempoEstimadoMin,
                    arista.CostoPeaje);
                InsertarOActualizarAristaDirigida(indiceDestino, inversa);
            }
        }

        public bool EliminarArista(string idOrigen, string idDestino, bool esBidireccional = true)
        {
            ValidarNoLiberado();
            int indiceOrigen = ObtenerIndiceNodo(idOrigen);
            int indiceDestino = ObtenerIndiceNodo(idDestino);

            if (indiceOrigen == -1 || indiceDestino == -1)
            {
                return false;
            }

            string destinoNormalizado = _nodos[indiceDestino].Id;
            string origenNormalizado = _nodos[indiceOrigen].Id;

            bool eliminadaDirecta = _listasAdyacencia[indiceOrigen].EliminarPrimeroQueCumpla(
                a => string.Equals(a.IdDestino, destinoNormalizado, StringComparison.OrdinalIgnoreCase));

            if (eliminadaDirecta)
            {
                _cantidadAristas--;
            }

            bool eliminadaInversa = false;
            if (esBidireccional)
            {
                eliminadaInversa = _listasAdyacencia[indiceDestino].EliminarPrimeroQueCumpla(
                    a => string.Equals(a.IdDestino, origenNormalizado, StringComparison.OrdinalIgnoreCase));
                if (eliminadaInversa)
                {
                    _cantidadAristas--;
                }
            }

            return eliminadaDirecta || eliminadaInversa;
        }

        public int ObtenerIndiceNodo(string idNodo)
        {
            ValidarNoLiberado();
            if (string.IsNullOrWhiteSpace(idNodo))
            {
                return -1;
            }

            string objetivo = idNodo.Trim();
            for (int i = 0; i < _nodos.Cantidad; i++)
            {
                if (string.Equals(_nodos[i].Id, objetivo, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        public NodoDistribucion ObtenerNodoPorIndice(int indice)
        {
            ValidarNoLiberado();
            return _nodos[indice];
        }

        public NodoDistribucion? BuscarNodo(string idNodo)
        {
            int indice = ObtenerIndiceNodo(idNodo);
            return indice == -1 ? null : _nodos[indice];
        }

        public NodoDistribucion[] ObtenerTodosLosNodos()
        {
            ValidarNoLiberado();
            return _nodos.CopiarAArreglo();
        }

        public AristaVial[] ObtenerAdyacentesPorIndice(int indice)
        {
            ValidarNoLiberado();
            return _listasAdyacencia[indice].CopiarAArreglo();
        }

        public AristaVial[] ObtenerTodasLasAristas()
        {
            ValidarNoLiberado();
            using ArregloDinamico<AristaVial> acumulador = new ArregloDinamico<AristaVial>(Math.Max(8, _cantidadAristas));
            for (int i = 0; i < _listasAdyacencia.Cantidad; i++)
            {
                _listasAdyacencia[i].Recorrer(arista => acumulador.Agregar(arista));
            }

            return acumulador.CopiarAArreglo();
        }

        public double[,] ObtenerMatrizAdyacencia()
        {
            ValidarNoLiberado();
            int total = _nodos.Cantidad;
            double[,] matriz = new double[total, total];

            for (int i = 0; i < total; i++)
            {
                for (int j = 0; j < total; j++)
                {
                    matriz[i, j] = i == j ? 0.0 : double.PositiveInfinity;
                }
            }

            for (int i = 0; i < total; i++)
            {
                int fila = i;
                _listasAdyacencia[i].Recorrer(arista =>
                {
                    int columna = ObtenerIndiceNodo(arista.IdDestino);
                    if (columna != -1)
                    {
                        matriz[fila, columna] = arista.DistanciaKm;
                    }
                });
            }

            return matriz;
        }

        public void AplicarMatrizAdyacencia(double[,] matrizDistancias, bool esBidireccional = true)
        {
            ValidarNoLiberado();
            if (matrizDistancias == null)
            {
                throw new ArgumentNullException(nameof(matrizDistancias));
            }

            int total = _nodos.Cantidad;
            if (matrizDistancias.GetLength(0) != total || matrizDistancias.GetLength(1) != total)
            {
                throw new ArgumentException($"La matriz de adyacencia debe ser de {total}x{total}.", nameof(matrizDistancias));
            }

            double tarifaPeaje = ConfiguracionLogistica.Actual.TarifaPeajePorKm;

            for (int i = 0; i < total; i++)
            {
                int inicioCol = esBidireccional ? i + 1 : 0;
                for (int j = inicioCol; j < total; j++)
                {
                    if (i == j)
                    {
                        continue;
                    }

                    double dist = matrizDistancias[i, j];
                    string idOrigen = _nodos[i].Id;
                    string idDestino = _nodos[j].Id;

                    if (double.IsPositiveInfinity(dist) || double.IsNaN(dist) || dist <= 0)
                    {
                        EliminarArista(idOrigen, idDestino, esBidireccional);
                    }
                    else
                    {
                        double tiempo = Math.Round(dist * 0.9, 1);
                        double peaje = Math.Round(dist * tarifaPeaje, 2);
                        AgregarArista(new AristaVial(idOrigen, idDestino, Math.Round(dist, 2), tiempo, peaje), esBidireccional);
                    }
                }
            }
        }

        public void Limpiar()
        {
            for (int i = 0; i < _listasAdyacencia.Cantidad; i++)
            {
                _listasAdyacencia[i].Dispose();
            }

            _listasAdyacencia.Limpiar();
            _nodos.Limpiar();
            _cantidadAristas = 0;
        }

        public void Dispose()
        {
            if (!_liberado)
            {
                Limpiar();
                _listasAdyacencia.Dispose();
                _nodos.Dispose();
                _liberado = true;
            }
        }

        private void InsertarOActualizarAristaDirigida(int indiceOrigen, AristaVial arista)
        {
            AristaVial? existente = _listasAdyacencia[indiceOrigen].Buscar(
                a => string.Equals(a.IdDestino, arista.IdDestino, StringComparison.OrdinalIgnoreCase));

            if (existente != null)
            {
                existente.ActualizarPeso(arista.DistanciaKm, arista.TiempoEstimadoMin, arista.CostoPeaje);
                return;
            }

            _listasAdyacencia[indiceOrigen].AgregarAlFinal(arista);
            _cantidadAristas++;
        }

        private void ValidarNoLiberado()
        {
            if (_liberado)
            {
                throw new ObjectDisposedException(nameof(GrafoPonderadoLogistico));
            }
        }
    }
}
