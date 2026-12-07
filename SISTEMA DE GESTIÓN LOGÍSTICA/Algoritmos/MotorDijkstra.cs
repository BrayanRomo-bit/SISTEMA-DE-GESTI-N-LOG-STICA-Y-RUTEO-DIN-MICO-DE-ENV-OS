using System.Diagnostics;
using System.Globalization;
using System.Text;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Algoritmos
{
    public sealed class MotorDijkstra : IAlgoritmoRuteo
    {
        public ResultadoDijkstra CalcularRutaOptima(
            IGrafoPonderado grafo,
            string idOrigen,
            string idDestino,
            IReconstructorRuta? reconstructorExterno = null)
        {
            if (grafo == null)
            {
                throw new ArgumentNullException(nameof(grafo));
            }
            if (grafo.CantidadNodos == 0)
            {
                throw new InvalidOperationException("El grafo logistico no contiene nodos registrados.");
            }

            int indiceOrigen = grafo.ObtenerIndiceNodo(idOrigen);
            int indiceDestino = grafo.ObtenerIndiceNodo(idDestino);

            if (indiceOrigen == -1)
            {
                throw new KeyNotFoundException($"El nodo origen '{idOrigen}' no pertenece al grafo.");
            }
            if (indiceDestino == -1)
            {
                throw new KeyNotFoundException($"El nodo destino '{idDestino}' no pertenece al grafo.");
            }

            Stopwatch cronometro = Stopwatch.StartNew();

            int totalNodos = grafo.CantidadNodos;
            double[] distancias = new double[totalNodos];
            double[] tiemposAcumulados = new double[totalNodos];
            int[] predecesores = new int[totalNodos];
            bool[] visitados = new bool[totalNodos];
            string[] etiquetas = new string[totalNodos];

            for (int i = 0; i < totalNodos; i++)
            {
                distancias[i] = double.PositiveInfinity;
                tiemposAcumulados[i] = double.PositiveInfinity;
                predecesores[i] = -1;
                visitados[i] = false;
                etiquetas[i] = grafo.ObtenerNodoPorIndice(i).Id;
            }

            distancias[indiceOrigen] = 0.0;
            tiemposAcumulados[indiceOrigen] = 0.0;

            using ColaMinimaInterna colaMinima = new ColaMinimaInterna(Math.Max(16, totalNodos * 2));
            using ArregloDinamico<PasoTrazaDijkstra> traza = new ArregloDinamico<PasoTrazaDijkstra>(Math.Max(8, totalNodos));

            colaMinima.Insertar(indiceOrigen, 0.0);
            int iteracion = 0;

            while (!colaMinima.EstaVacia)
            {
                colaMinima.ExtraerMinimo(out int u, out double distanciaExtraida);

                if (visitados[u])
                {
                    continue;
                }

                visitados[u] = true;
                iteracion++;

                StringBuilder relajaciones = new StringBuilder();
                AristaVial[] adyacentes = grafo.ObtenerAdyacentesPorIndice(u);

                for (int i = 0; i < adyacentes.Length; i++)
                {
                    AristaVial arista = adyacentes[i];
                    if (arista.PesoCompuesto < 0)
                    {
                        throw new InvalidOperationException("El algoritmo de Dijkstra no admite pesos negativos.");
                    }

                    int v = grafo.ObtenerIndiceNodo(arista.IdDestino);
                    if (v == -1 || visitados[v])
                    {
                        continue;
                    }

                    double nuevaDistancia = distanciaExtraida + arista.PesoCompuesto;
                    if (nuevaDistancia < distancias[v])
                    {
                        distancias[v] = nuevaDistancia;
                        tiemposAcumulados[v] = tiemposAcumulados[u] + arista.TiempoEstimadoMin;
                        predecesores[v] = u;
                        colaMinima.Insertar(v, nuevaDistancia);

                        if (relajaciones.Length > 0)
                        {
                            relajaciones.Append("; ");
                        }
                        relajaciones.Append(string.Format(
                            CultureInfo.InvariantCulture,
                            "{0}->{1} ({2:F1} km)",
                            etiquetas[u],
                            etiquetas[v],
                            nuevaDistancia));
                    }
                }

                string textoRelajaciones = relajaciones.Length > 0 ? relajaciones.ToString() : "Sin mejoras";
                string resumenVector = FormatearVectorDistancias(etiquetas, distancias);

                traza.Agregar(new PasoTrazaDijkstra(
                    iteracion,
                    etiquetas[u],
                    Math.Round(distanciaExtraida, 2),
                    textoRelajaciones,
                    resumenVector));
            }

            bool esAlcanzable = !double.IsPositiveInfinity(distancias[indiceDestino]);
            string[] rutaNodos = Array.Empty<string>();

            if (esAlcanzable)
            {
                rutaNodos = reconstructorExterno != null
                    ? reconstructorExterno.ReconstruirCamino(indiceOrigen, indiceDestino, predecesores, etiquetas)
                    : ExtraerSecuenciaIterativa(indiceOrigen, indiceDestino, predecesores, etiquetas);
            }

            cronometro.Stop();
            long microsegundos = (long)(cronometro.Elapsed.TotalMilliseconds * 1000.0);

            return new ResultadoDijkstra(
                etiquetas[indiceOrigen],
                etiquetas[indiceDestino],
                esAlcanzable,
                esAlcanzable ? Math.Round(distancias[indiceDestino], 2) : double.PositiveInfinity,
                esAlcanzable ? Math.Round(tiemposAcumulados[indiceDestino], 1) : double.PositiveInfinity,
                rutaNodos,
                distancias,
                predecesores,
                etiquetas,
                traza.CopiarAArreglo(),
                microsegundos);
        }

        private static string[] ExtraerSecuenciaIterativa(int origen, int destino, int[] predecesores, string[] etiquetas)
        {
            using ArregloDinamico<string> inverso = new ArregloDinamico<string>(16);
            int actual = destino;
            int limiteSeguridad = etiquetas.Length + 1;
            int pasos = 0;

            while (actual != -1 && pasos < limiteSeguridad)
            {
                inverso.Agregar(etiquetas[actual]);
                if (actual == origen)
                {
                    break;
                }
                actual = predecesores[actual];
                pasos++;
            }

            string[] ordenado = new string[inverso.Cantidad];
            for (int i = 0; i < inverso.Cantidad; i++)
            {
                ordenado[i] = inverso[inverso.Cantidad - 1 - i];
            }

            return ordenado;
        }

        private static string FormatearVectorDistancias(string[] etiquetas, double[] distancias)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < etiquetas.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(" | ");
                }

                string valor = double.IsPositiveInfinity(distancias[i])
                    ? "INF"
                    : distancias[i].ToString("F1", CultureInfo.InvariantCulture);
                sb.Append(etiquetas[i]).Append('=').Append(valor);
            }

            return sb.ToString();
        }
    }
}
