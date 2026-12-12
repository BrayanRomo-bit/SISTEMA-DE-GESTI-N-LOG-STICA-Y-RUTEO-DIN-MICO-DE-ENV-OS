using System.Diagnostics;
using System.Globalization;
using System.Text;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Algoritmos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Servicios
{
    public sealed class BancoPruebasRendimiento
    {
        private readonly OrdenadorQuickSort _ordenador;
        private readonly BuscadorSecuencialYBinario _buscador;

        public static int[] TamanosOficiales => ConfiguracionLogistica.Actual.TamanosBenchmark;

        public BancoPruebasRendimiento(OrdenadorQuickSort ordenador, BuscadorSecuencialYBinario buscador)
        {
            _ordenador = ordenador ?? throw new ArgumentNullException(nameof(ordenador));
            _buscador = buscador ?? throw new ArgumentNullException(nameof(buscador));
        }

        public PaqueteEnvio[] GenerarLoteAleatorio(int cantidad, int semilla = 2026)
        {
            if (cantidad <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad de elementos debe ser positiva.");
            }

            Random generador = new Random(semilla + cantidad);
            PaqueteEnvio[] lote = new PaqueteEnvio[cantidad];
            string[] destinos = new[] { "DOM-01", "DOM-02", "DOM-03", "ACO-01", "ACO-02" };

            for (int i = 0; i < cantidad; i++)
            {
                int codigoAleatorio = generador.Next(100000, 999999);
                string guia = $"GUIA-{codigoAleatorio:D6}-{i:D6}";
                double peso = Math.Round(0.5 + (generador.NextDouble() * 49.5), 2);
                double volumen = Math.Round(0.02 + (generador.NextDouble() * 0.98), 3);
                int codigoPostal = generador.Next(10000, 99000);
                NivelUrgencia urgencia = (NivelUrgencia)generador.Next(1, 4);
                string destino = destinos[generador.Next(destinos.Length)];

                lote[i] = new PaqueteEnvio(guia, peso, volumen, codigoPostal, urgencia, destino);
            }

            return lote;
        }

        public ResultadoBenchmarkOrdenamiento[] EjecutarSuiteOrdenamiento(
            CriterioOrdenamiento criterio,
            int[]? tamanosPersonalizados = null,
            IProgress<string>? progreso = null)
        {
            int[] tamanos = tamanosPersonalizados ?? TamanosOficiales;
            ResultadoBenchmarkOrdenamiento[] resultados = new ResultadoBenchmarkOrdenamiento[tamanos.Length];

            progreso?.Report("Calentando JIT para QuickSort...");
            PaqueteEnvio[] calentamiento = GenerarLoteAleatorio(2000, 99);
            _ordenador.Ordenar(calentamiento, criterio, out _, out _);

            Process procesoActual = Process.GetCurrentProcess();

            for (int i = 0; i < tamanos.Length; i++)
            {
                int n = tamanos[i];
                progreso?.Report($"QuickSort ({criterio}): probando N = {n:N0}...");
                PaqueteEnvio[] lote = GenerarLoteAleatorio(n, 2026);

                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                long memoriaAntes = GC.GetTotalMemory(true);
                TimeSpan cpuAntes = procesoActual.TotalProcessorTime;
                Stopwatch cronometro = Stopwatch.StartNew();

                _ordenador.Ordenar(lote, criterio, out long comparaciones, out long intercambios);

                cronometro.Stop();
                TimeSpan cpuDespues = procesoActual.TotalProcessorTime;
                long memoriaDespues = GC.GetTotalMemory(false);

                double tiempoRealMs = Math.Round(cronometro.Elapsed.TotalMilliseconds, 3);
                double tiempoCpuMs = Math.Round(Math.Max(0.001, (cpuDespues - cpuAntes).TotalMilliseconds), 3);
                double valorTeorico = Math.Round(n * Math.Log2(n), 2);
                double memoriaKb = Math.Round(Math.Max(0, memoriaDespues - memoriaAntes) / 1024.0, 2);
                bool verificado = _ordenador.EstaOrdenado(lote, criterio);

                resultados[i] = new ResultadoBenchmarkOrdenamiento(
                    n,
                    criterio,
                    tiempoRealMs,
                    tiempoCpuMs,
                    comparaciones,
                    intercambios,
                    valorTeorico,
                    memoriaKb,
                    verificado);
            }

            return resultados;
        }

        public ResultadoBenchmarkBusqueda[] EjecutarSuiteBusqueda(
            int cantidadConsultas = 500,
            IIndiceBusquedaPaquetes? indiceExterno = null,
            int[]? tamanosPersonalizados = null,
            IProgress<string>? progreso = null)
        {
            if (cantidadConsultas <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidadConsultas), "La cantidad de consultas debe ser positiva.");
            }

            int[] tamanos = tamanosPersonalizados ?? TamanosOficiales;
            ResultadoBenchmarkBusqueda[] resultados = new ResultadoBenchmarkBusqueda[tamanos.Length];

            CalentarBusquedas(indiceExterno);

            for (int i = 0; i < tamanos.Length; i++)
            {
                int n = tamanos[i];
                string nombreEtiqueta = indiceExterno != null ? indiceExterno.NombreEstructura : "Busqueda Binaria O(log n)";
                progreso?.Report($"Busqueda ({nombreEtiqueta}): probando N = {n:N0}...");

                PaqueteEnvio[] loteDesordenado = GenerarLoteAleatorio(n, 4040);
                string[] guiasObjetivo = SeleccionarGuiasObjetivo(loteDesordenado, cantidadConsultas, 777 + n);

                double tiempoSecuencialMs = MedirBusquedaSecuencial(loteDesordenado, guiasObjetivo, out long comparacionesSecuencial);

                long comparacionesIndexado;
                double tiempoIndexadoMs;
                string nombreMetodo;

                if (indiceExterno != null)
                {
                    nombreMetodo = indiceExterno.NombreEstructura;
                    tiempoIndexadoMs = MedirBusquedaIndice(loteDesordenado, guiasObjetivo, indiceExterno, out comparacionesIndexado);
                }
                else
                {
                    nombreMetodo = "Busqueda Binaria O(log n)";
                    tiempoIndexadoMs = MedirBusquedaBinaria(loteDesordenado, guiasObjetivo, out comparacionesIndexado);
                }

                double aceleracion = Math.Round(tiempoSecuencialMs / tiempoIndexadoMs, 2);

                resultados[i] = new ResultadoBenchmarkBusqueda(
                    n,
                    cantidadConsultas,
                    nombreMetodo,
                    tiempoSecuencialMs,
                    tiempoIndexadoMs,
                    comparacionesSecuencial,
                    comparacionesIndexado,
                    aceleracion);
            }

            return resultados;
        }

        public ResultadoBenchmarkBusqueda[] EjecutarSuiteBusquedaCompleta(
            int cantidadConsultas = 500,
            int[]? tamanosPersonalizados = null,
            IProgress<string>? progreso = null)
        {
            if (cantidadConsultas <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidadConsultas), "La cantidad de consultas debe ser positiva.");
            }

            int[] tamanos = tamanosPersonalizados ?? TamanosOficiales;
            ResultadoBenchmarkBusqueda[] resultados = new ResultadoBenchmarkBusqueda[tamanos.Length * 3];

            using TablaHashPaquetes hashCalentamiento = new TablaHashPaquetes();
            using ArbolBinarioBusquedaPaquetes abbCalentamiento = new ArbolBinarioBusquedaPaquetes();
            CalentarBusquedas(hashCalentamiento);
            CalentarBusquedas(abbCalentamiento);

            int idx = 0;
            for (int i = 0; i < tamanos.Length; i++)
            {
                int n = tamanos[i];
                progreso?.Report($"Busqueda comparativa (Binaria + ABB + Hash): probando N = {n:N0}...");

                PaqueteEnvio[] loteDesordenado = GenerarLoteAleatorio(n, 4040);
                string[] guiasObjetivo = SeleccionarGuiasObjetivo(loteDesordenado, cantidadConsultas, 777 + n);

                double tiempoSecuencialMs = MedirBusquedaSecuencial(loteDesordenado, guiasObjetivo, out long comparacionesSecuencial);

                // 1. Busqueda Binaria O(log n)
                double tiempoBinariaMs = MedirBusquedaBinaria(loteDesordenado, guiasObjetivo, out long compBinaria);
                resultados[idx++] = new ResultadoBenchmarkBusqueda(
                    n,
                    cantidadConsultas,
                    "Busqueda Binaria O(log n)",
                    tiempoSecuencialMs,
                    tiempoBinariaMs,
                    comparacionesSecuencial,
                    compBinaria,
                    Math.Round(tiempoSecuencialMs / tiempoBinariaMs, 2));

                // 2. Arbol Binario de Busqueda (ABB/AVL) O(log n)
                using (ArbolBinarioBusquedaPaquetes abb = new ArbolBinarioBusquedaPaquetes())
                {
                    double tiempoAbbMs = MedirBusquedaIndice(loteDesordenado, guiasObjetivo, abb, out long compAbb);
                    resultados[idx++] = new ResultadoBenchmarkBusqueda(
                        n,
                        cantidadConsultas,
                        abb.NombreEstructura,
                        tiempoSecuencialMs,
                        tiempoAbbMs,
                        comparacionesSecuencial,
                        compAbb,
                        Math.Round(tiempoSecuencialMs / tiempoAbbMs, 2));
                }

                // 3. Tabla Hash O(1)
                using (TablaHashPaquetes tablaHash = new TablaHashPaquetes())
                {
                    double tiempoHashMs = MedirBusquedaIndice(loteDesordenado, guiasObjetivo, tablaHash, out long compHash);
                    resultados[idx++] = new ResultadoBenchmarkBusqueda(
                        n,
                        cantidadConsultas,
                        tablaHash.NombreEstructura,
                        tiempoSecuencialMs,
                        tiempoHashMs,
                        comparacionesSecuencial,
                        compHash,
                        Math.Round(tiempoSecuencialMs / tiempoHashMs, 2));
                }
            }

            return resultados;
        }

        private void CalentarBusquedas(IIndiceBusquedaPaquetes? indiceExterno)
        {
            PaqueteEnvio[] lote = GenerarLoteAleatorio(500, 111);
            string[] guias = SeleccionarGuiasObjetivo(lote, 20, 222);
            MedirBusquedaSecuencial(lote, guias, out _);
            MedirBusquedaBinaria(lote, guias, out _);
            if (indiceExterno != null)
            {
                MedirBusquedaIndice(lote, guias, indiceExterno, out _);
                indiceExterno.Limpiar();
            }
        }

        private static string[] SeleccionarGuiasObjetivo(PaqueteEnvio[] lote, int cantidadConsultas, int semilla)
        {
            Random selector = new Random(semilla);
            string[] guiasObjetivo = new string[cantidadConsultas];
            for (int q = 0; q < cantidadConsultas; q++)
            {
                guiasObjetivo[q] = lote[selector.Next(lote.Length)].NumeroGuia;
            }
            return guiasObjetivo;
        }

        private double MedirBusquedaSecuencial(PaqueteEnvio[] loteDesordenado, string[] guiasObjetivo, out long comparaciones)
        {
            comparaciones = 0;
            Stopwatch reloj = Stopwatch.StartNew();
            for (int q = 0; q < guiasObjetivo.Length; q++)
            {
                _buscador.BuscarSecuencial(loteDesordenado, guiasObjetivo[q], out long comp);
                comparaciones += comp;
            }
            reloj.Stop();
            return Math.Round(Math.Max(0.001, reloj.Elapsed.TotalMilliseconds), 3);
        }

        private double MedirBusquedaBinaria(PaqueteEnvio[] loteDesordenado, string[] guiasObjetivo, out long comparaciones)
        {
            PaqueteEnvio[] loteOrdenado = new PaqueteEnvio[loteDesordenado.Length];
            Array.Copy(loteDesordenado, loteOrdenado, loteDesordenado.Length);
            _ordenador.OrdenarPorNumeroGuia(loteOrdenado, out _, out _);

            comparaciones = 0;
            Stopwatch reloj = Stopwatch.StartNew();
            for (int q = 0; q < guiasObjetivo.Length; q++)
            {
                _buscador.BuscarBinariaOrdenada(loteOrdenado, guiasObjetivo[q], out long comp);
                comparaciones += comp;
            }
            reloj.Stop();
            return Math.Round(Math.Max(0.001, reloj.Elapsed.TotalMilliseconds), 3);
        }

        private static double MedirBusquedaIndice(
            PaqueteEnvio[] loteDesordenado,
            string[] guiasObjetivo,
            IIndiceBusquedaPaquetes indice,
            out long comparaciones)
        {
            indice.Limpiar();
            for (int k = 0; k < loteDesordenado.Length; k++)
            {
                indice.Insertar(loteDesordenado[k]);
            }

            comparaciones = 0;
            Stopwatch reloj = Stopwatch.StartNew();
            for (int q = 0; q < guiasObjetivo.Length; q++)
            {
                indice.Buscar(guiasObjetivo[q], out long comp);
                comparaciones += comp;
            }
            reloj.Stop();
            return Math.Round(Math.Max(0.001, reloj.Elapsed.TotalMilliseconds), 3);
        }

        public string GenerarResumenEjecutivo(
            ResultadoBenchmarkOrdenamiento[] ordenamiento,
            ResultadoBenchmarkBusqueda[] busqueda)
        {
            List<string> partes = new List<string>();

            if (ordenamiento.Length > 0)
            {
                ResultadoBenchmarkOrdenamiento mayor = ordenamiento[ordenamiento.Length - 1];
                double ratio = mayor.ValorTeoricoNLogN > 0
                    ? mayor.Comparaciones / mayor.ValorTeoricoNLogN
                    : 0;
                partes.Add(string.Format(
                    CultureInfo.InvariantCulture,
                    "QuickSort ({0:N0}): {1:F1} ms | Comp/(n log2 n) = {2:F2}",
                    mayor.CantidadElementos,
                    mayor.TiempoRealMs,
                    ratio));
            }

            if (busqueda.Length > 0)
            {
                int maxN = 0;
                for (int i = 0; i < busqueda.Length; i++)
                {
                    if (busqueda[i].CantidadElementos > maxN)
                    {
                        maxN = busqueda[i].CantidadElementos;
                    }
                }

                ResultadoBenchmarkBusqueda? ganador = null;
                for (int i = 0; i < busqueda.Length; i++)
                {
                    if (busqueda[i].CantidadElementos == maxN &&
                        (ganador == null || busqueda[i].TiempoIndexadoMs < ganador.TiempoIndexadoMs))
                    {
                        ganador = busqueda[i];
                    }
                }

                if (ganador != null)
                {
                    partes.Add(string.Format(
                        CultureInfo.InvariantCulture,
                        "Mejor busqueda ({0:N0}): {1} ({2:F3} ms, {3:F1}x vs Secuencial)",
                        ganador.CantidadElementos,
                        ganador.MetodoComparado,
                        ganador.TiempoIndexadoMs,
                        ganador.FactorAceleracion));
                }
            }

            return partes.Count > 0 ? string.Join("  |  ", partes) : "Sin resultados de benchmark.";
        }

        public string GenerarReporteCsv(
            ResultadoBenchmarkOrdenamiento[] ordenamiento,
            ResultadoBenchmarkBusqueda[] busqueda)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("TIPO,N,CRITERIO_O_METODO,TIEMPO_REAL_MS,TIEMPO_CPU_O_INDEXADO_MS,COMPARACIONES_A,INTERCAMBIOS_O_COMP_B,TEORICO_O_ACELERACION,MEMORIA_KB_O_RATIO");

            for (int i = 0; i < ordenamiento.Length; i++)
            {
                ResultadoBenchmarkOrdenamiento r = ordenamiento[i];
                sb.AppendLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "ORDENAMIENTO,{0},{1},{2:F3},{3:F3},{4},{5},{6:F2},{7:F2}",
                    r.CantidadElementos,
                    r.Criterio,
                    r.TiempoRealMs,
                    r.TiempoCpuMs,
                    r.Comparaciones,
                    r.Intercambios,
                    r.ValorTeoricoNLogN,
                    r.MemoriaEstimadaKb));
            }

            for (int i = 0; i < busqueda.Length; i++)
            {
                ResultadoBenchmarkBusqueda b = busqueda[i];
                double reduccionComp = b.ComparacionesIndexado > 0
                    ? (double)b.ComparacionesSecuencial / b.ComparacionesIndexado
                    : 0;
                sb.AppendLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "BUSQUEDA,{0},{1},{2:F3},{3:F3},{4},{5},{6:F2},{7:F2}",
                    b.CantidadElementos,
                    b.MetodoComparado,
                    b.TiempoSecuencialMs,
                    b.TiempoIndexadoMs,
                    b.ComparacionesSecuencial,
                    b.ComparacionesIndexado,
                    b.FactorAceleracion,
                    reduccionComp));
            }

            return sb.ToString();
        }
    }
}
