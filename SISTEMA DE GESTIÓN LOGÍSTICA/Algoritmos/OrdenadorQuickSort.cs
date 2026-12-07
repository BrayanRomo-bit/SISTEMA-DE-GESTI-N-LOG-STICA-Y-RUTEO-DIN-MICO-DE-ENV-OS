using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Algoritmos
{
    public sealed class OrdenadorQuickSort : IOrdenadorPaquetes
    {
        public void Ordenar(
            PaqueteEnvio[] paquetes,
            CriterioOrdenamiento criterio,
            out long comparaciones,
            out long intercambios)
        {
            if (paquetes == null)
            {
                throw new ArgumentNullException(nameof(paquetes));
            }

            comparaciones = 0;
            intercambios = 0;

            if (paquetes.Length <= 1)
            {
                return;
            }

            QuickSortIterativoCola(paquetes, 0, paquetes.Length - 1, criterio, ref comparaciones, ref intercambios);
        }

        public void OrdenarPorNumeroGuia(
            PaqueteEnvio[] paquetes,
            out long comparaciones,
            out long intercambios)
        {
            if (paquetes == null)
            {
                throw new ArgumentNullException(nameof(paquetes));
            }

            comparaciones = 0;
            intercambios = 0;

            if (paquetes.Length <= 1)
            {
                return;
            }

            QuickSortPorGuia(paquetes, 0, paquetes.Length - 1, ref comparaciones, ref intercambios);
        }

        public bool EstaOrdenado(PaqueteEnvio[] paquetes, CriterioOrdenamiento criterio)
        {
            if (paquetes == null || paquetes.Length <= 1)
            {
                return true;
            }

            for (int i = 1; i < paquetes.Length; i++)
            {
                if (Comparar(paquetes[i - 1], paquetes[i], criterio) > 0)
                {
                    return false;
                }
            }

            return true;
        }

        private static void QuickSortIterativoCola(
            PaqueteEnvio[] arreglo,
            int izquierda,
            int derecha,
            CriterioOrdenamiento criterio,
            ref long comparaciones,
            ref long intercambios)
        {
            while (izquierda < derecha)
            {
                int indicePivote = ParticionarHoare(arreglo, izquierda, derecha, criterio, ref comparaciones, ref intercambios);
                int tamanoIzquierda = indicePivote - izquierda + 1;
                int tamanoDerecha = derecha - indicePivote;

                if (tamanoIzquierda < tamanoDerecha)
                {
                    QuickSortIterativoCola(arreglo, izquierda, indicePivote, criterio, ref comparaciones, ref intercambios);
                    izquierda = indicePivote + 1;
                }
                else
                {
                    QuickSortIterativoCola(arreglo, indicePivote + 1, derecha, criterio, ref comparaciones, ref intercambios);
                    derecha = indicePivote;
                }
            }
        }

        private static int ParticionarHoare(
            PaqueteEnvio[] arreglo,
            int izquierda,
            int derecha,
            CriterioOrdenamiento criterio,
            ref long comparaciones,
            ref long intercambios)
        {
            int medio = izquierda + ((derecha - izquierda) / 2);
            PaqueteEnvio pivote = SeleccionarMedianaDeTres(arreglo, izquierda, medio, derecha, criterio, ref comparaciones);

            int i = izquierda - 1;
            int j = derecha + 1;

            while (true)
            {
                do
                {
                    i++;
                    comparaciones++;
                } while (Comparar(arreglo[i], pivote, criterio) < 0);

                do
                {
                    j--;
                    comparaciones++;
                } while (Comparar(arreglo[j], pivote, criterio) > 0);

                if (i >= j)
                {
                    return j;
                }

                Intercambiar(arreglo, i, j);
                intercambios++;
            }
        }

        private static PaqueteEnvio SeleccionarMedianaDeTres(
            PaqueteEnvio[] arreglo,
            int a,
            int b,
            int c,
            CriterioOrdenamiento criterio,
            ref long comparaciones)
        {
            comparaciones++;
            bool ab = Comparar(arreglo[a], arreglo[b], criterio) <= 0;
            comparaciones++;
            bool bc = Comparar(arreglo[b], arreglo[c], criterio) <= 0;
            comparaciones++;
            bool ac = Comparar(arreglo[a], arreglo[c], criterio) <= 0;

            if (ab)
            {
                if (bc) return arreglo[b];
                return ac ? arreglo[c] : arreglo[a];
            }
            else
            {
                if (!bc) return arreglo[b];
                return ac ? arreglo[a] : arreglo[c];
            }
        }

        private static int Comparar(PaqueteEnvio a, PaqueteEnvio b, CriterioOrdenamiento criterio)
        {
            return criterio switch
            {
                CriterioOrdenamiento.PesoKg => a.PesoKg.CompareTo(b.PesoKg),
                CriterioOrdenamiento.CodigoPostal => a.CodigoPostalDestino.CompareTo(b.CodigoPostalDestino),
                CriterioOrdenamiento.Urgencia => ((int)b.Urgencia).CompareTo((int)a.Urgencia),
                _ => a.PesoKg.CompareTo(b.PesoKg)
            };
        }

        private static void QuickSortPorGuia(
            PaqueteEnvio[] arreglo,
            int izquierda,
            int derecha,
            ref long comparaciones,
            ref long intercambios)
        {
            while (izquierda < derecha)
            {
                int pivote = ParticionarPorGuia(arreglo, izquierda, derecha, ref comparaciones, ref intercambios);
                if (pivote - izquierda < derecha - pivote)
                {
                    QuickSortPorGuia(arreglo, izquierda, pivote, ref comparaciones, ref intercambios);
                    izquierda = pivote + 1;
                }
                else
                {
                    QuickSortPorGuia(arreglo, pivote + 1, derecha, ref comparaciones, ref intercambios);
                    derecha = pivote;
                }
            }
        }

        private static int ParticionarPorGuia(
            PaqueteEnvio[] arreglo,
            int izquierda,
            int derecha,
            ref long comparaciones,
            ref long intercambios)
        {
            int medio = izquierda + ((derecha - izquierda) / 2);
            string pivote = arreglo[medio].NumeroGuia;

            int i = izquierda - 1;
            int j = derecha + 1;

            while (true)
            {
                do
                {
                    i++;
                    comparaciones++;
                } while (string.CompareOrdinal(arreglo[i].NumeroGuia, pivote) < 0);

                do
                {
                    j--;
                    comparaciones++;
                } while (string.CompareOrdinal(arreglo[j].NumeroGuia, pivote) > 0);

                if (i >= j)
                {
                    return j;
                }

                Intercambiar(arreglo, i, j);
                intercambios++;
            }
        }

        private static void Intercambiar(PaqueteEnvio[] arreglo, int i, int j)
        {
            PaqueteEnvio temporal = arreglo[i];
            arreglo[i] = arreglo[j];
            arreglo[j] = temporal;
        }
    }
}
