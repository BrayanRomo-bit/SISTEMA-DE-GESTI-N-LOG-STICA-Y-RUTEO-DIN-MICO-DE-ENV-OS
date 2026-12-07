using System;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Algoritmos
{
    /// <summary>
    /// Reconstruye la hoja de ruta siguiendo el vector de predecesores generado por Dijkstra.
    /// La recursión baja del destino hacia el origen y agrega cada nodo al regresar,
    /// así la ruta sale en orden origen → destino sin invertir arreglos.
    /// Si el destino no es alcanzable devuelve un arreglo vacío (RF-17).
    /// Complejidad: tiempo O(k), donde k es el número de nodos de la ruta. Espacio O(k) de pila.
    /// </summary>
    public sealed class ReconstructorRutaRecursiva : IReconstructorRuta
    {
        public string[] ReconstruirCamino(
            int indiceOrigen,
            int indiceDestino,
            int[] predecesores,
            string[] etiquetasNodos)
        {
            if (predecesores is null) throw new ArgumentNullException(nameof(predecesores));
            if (etiquetasNodos is null) throw new ArgumentNullException(nameof(etiquetasNodos));
            if (predecesores.Length != etiquetasNodos.Length)
                throw new ArgumentException("El vector de predecesores y las etiquetas deben tener la misma longitud.");

            ValidarIndice(indiceOrigen, etiquetasNodos.Length, nameof(indiceOrigen));
            ValidarIndice(indiceDestino, etiquetasNodos.Length, nameof(indiceDestino));

            // Destino inalcanzable: sin predecesor y distinto del origen.
            if (indiceDestino != indiceOrigen && predecesores[indiceDestino] == -1)
                return Array.Empty<string>();

            using ArregloDinamico<string> ruta = new ArregloDinamico<string>(16);
            RecorrerHaciaOrigen(indiceDestino, indiceOrigen, predecesores, etiquetasNodos, ruta, 0);
            return ruta.CopiarAArreglo();
        }

        private static void RecorrerHaciaOrigen(
            int actual,
            int origen,
            int[] predecesores,
            string[] etiquetas,
            ArregloDinamico<string> ruta,
            int profundidad)
        {
            // Una ruta válida nunca tiene más nodos que el grafo. Si se excede, hay un ciclo.
            if (profundidad > predecesores.Length)
                throw new InvalidOperationException("Ciclo detectado en el vector de predecesores.");

            if (actual != origen)
            {
                int anterior = predecesores[actual];
                if (anterior == -1)
                    throw new InvalidOperationException($"El nodo '{etiquetas[actual]}' no tiene predecesor.");

                RecorrerHaciaOrigen(anterior, origen, predecesores, etiquetas, ruta, profundidad + 1);
            }

            ruta.Agregar(etiquetas[actual]);
        }

        private static void ValidarIndice(int indice, int limite, string nombreParametro)
        {
            if (indice < 0 || indice >= limite)
                throw new ArgumentOutOfRangeException(nombreParametro, indice, "Índice fuera de rango.");
        }
    }
}
