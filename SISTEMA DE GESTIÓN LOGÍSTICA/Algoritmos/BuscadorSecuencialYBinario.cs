using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Algoritmos
{
    public sealed class BuscadorSecuencialYBinario
    {
        public PaqueteEnvio? BuscarSecuencial(PaqueteEnvio[] catalogo, string numeroGuia, out long comparaciones)
        {
            if (catalogo == null)
            {
                throw new ArgumentNullException(nameof(catalogo));
            }

            comparaciones = 0;
            if (string.IsNullOrWhiteSpace(numeroGuia))
            {
                return null;
            }

            string objetivo = numeroGuia.Trim().ToUpperInvariant();
            for (int i = 0; i < catalogo.Length; i++)
            {
                comparaciones++;
                if (string.CompareOrdinal(catalogo[i].NumeroGuia, objetivo) == 0)
                {
                    return catalogo[i];
                }
            }

            return null;
        }

        public PaqueteEnvio? BuscarBinariaOrdenada(PaqueteEnvio[] catalogoOrdenado, string numeroGuia, out long comparaciones)
        {
            if (catalogoOrdenado == null)
            {
                throw new ArgumentNullException(nameof(catalogoOrdenado));
            }

            comparaciones = 0;
            if (string.IsNullOrWhiteSpace(numeroGuia))
            {
                return null;
            }

            string objetivo = numeroGuia.Trim().ToUpperInvariant();
            int izquierda = 0;
            int derecha = catalogoOrdenado.Length - 1;

            while (izquierda <= derecha)
            {
                int medio = izquierda + ((derecha - izquierda) / 2);
                comparaciones++;
                int relacion = string.CompareOrdinal(catalogoOrdenado[medio].NumeroGuia, objetivo);

                if (relacion == 0)
                {
                    return catalogoOrdenado[medio];
                }

                if (relacion < 0)
                {
                    izquierda = medio + 1;
                }
                else
                {
                    derecha = medio - 1;
                }
            }

            return null;
        }
    }
}
