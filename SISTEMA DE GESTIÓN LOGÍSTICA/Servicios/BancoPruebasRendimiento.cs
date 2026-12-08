using System.Diagnostics;
using System.Globalization;
using System.Text;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Algoritmos;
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
            int[]? tamanosPersonalizados = null)
        {
            int[] tamanos = tamanosPersonalizados ?? TamanosOficiales;
            ResultadoBenchmarkOrdenamiento[] resultados = new ResultadoBenchmarkOrdenamiento[tamanos.Length];

            PaqueteEnvio[] calentamiento = GenerarLoteAleatorio(2000, 99);
            _ordenador.Ordenar(calentamiento, criterio, out _, out _);

            Process procesoActual = Process.GetCurrentProcess();

            for (int i = 0; i < tamanos.Length; i++)
            {
                int n = tamanos[i];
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
            int[]? tamanosPersonalizados = null)
        {
            if (cantidadConsultas <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cantidadConsultas), "La cantidad de consultas debe ser positiva.");
            }

            int[] tamanos = tamanosPersonalizados ?? TamanosOficiales;
            ResultadoBenchmarkBusqueda[] resultados = new ResultadoBenchmarkBusqueda[tamanos.Length];

            for (int i = 0; i < tamanos.Length; i++)
            {
                int n = tamanos[i];
                PaqueteEnvio[] loteDesordenado = GenerarLoteAleatorio(n, 4040);
                PaqueteEnvio[] loteOrdenado = new PaqueteEnvio[n];
                Array.Copy(loteDesordenado, loteOrdenado, n);

                Random selector = new Random(777 + n);
                string[] guiasObjetivo = new string[cantidadConsultas];
                for (int q = 0; q < cantidadConsultas; q++)
                {
                    guiasObjetivo[q] = loteDesordenado[selector.Next(n)].NumeroGuia;
                }

                long comparacionesSecuencial = 0;
                Stopwatch relojSecuencial = Stopwatch.StartNew();
                for (int q = 0; q < cantidadConsultas; q++)
                {
                    _buscador.BuscarSecuencial(loteDesordenado, guiasObjetivo[q], out long comp);
                    comparacionesSecuencial += comp;
                }
                relojSecuencial.Stop();

                long comparacionesIndexado = 0;
                double tiempoIndexadoMs;
                string nombreMetodo;

                if (indiceExterno != null)
                {
                    nombreMetodo = indiceExterno.NombreEstructura;
                    indiceExterno.Limpiar();
                    for (int k = 0; k < n; k++)
                    {
                        indiceExterno.Insertar(loteDesordenado[k]);
                    }

                    Stopwatch relojExterno = Stopwatch.StartNew();
                    for (int q = 0; q < cantidadConsultas; q++)
                    {
                        indiceExterno.Buscar(guiasObjetivo[q], out long comp);
                        comparacionesIndexado += comp;
                    }
                    relojExterno.Stop();
                    tiempoIndexadoMs = Math.Round(Math.Max(0.001, relojExterno.Elapsed.TotalMilliseconds), 3);
                }
                else
                {
                    nombreMetodo = "Busqueda Binaria O(log n)";
                    _ordenador.OrdenarPorNumeroGuia(loteOrdenado, out _, out _);

                    Stopwatch relojBinario = Stopwatch.StartNew();
                    for (int q = 0; q < cantidadConsultas; q++)
                    {
                        _buscador.BuscarBinariaOrdenada(loteOrdenado, guiasObjetivo[q], out long comp);
                        comparacionesIndexado += comp;
                    }
                    relojBinario.Stop();
                    tiempoIndexadoMs = Math.Round(Math.Max(0.001, relojBinario.Elapsed.TotalMilliseconds), 3);
                }

                double tiempoSecuencialMs = Math.Round(Math.Max(0.001, relojSecuencial.Elapsed.TotalMilliseconds), 3);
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

        public string GenerarReporteCsv(
            ResultadoBenchmarkOrdenamiento[] ordenamiento,
            ResultadoBenchmarkBusqueda[] busqueda)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("TIPO,N,CRITERIO_O_METODO,TIEMPO_REAL_MS,TIEMPO_CPU_O_INDEXADO_MS,COMPARACIONES_A,INTERCAMBIOS_O_COMP_B,TEORICO_O_ACELERACION");

            for (int i = 0; i < ordenamiento.Length; i++)
            {
                ResultadoBenchmarkOrdenamiento r = ordenamiento[i];
                sb.AppendLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "ORDENAMIENTO,{0},{1},{2:F3},{3:F3},{4},{5},{6:F2}",
                    r.CantidadElementos,
                    r.Criterio,
                    r.TiempoRealMs,
                    r.TiempoCpuMs,
                    r.Comparaciones,
                    r.Intercambios,
                    r.ValorTeoricoNLogN));
            }

            for (int i = 0; i < busqueda.Length; i++)
            {
                ResultadoBenchmarkBusqueda b = busqueda[i];
                sb.AppendLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "BUSQUEDA,{0},{1},{2:F3},{3:F3},{4},{5},{6:F2}",
                    b.CantidadElementos,
                    b.MetodoComparado,
                    b.TiempoSecuencialMs,
                    b.TiempoIndexadoMs,
                    b.ComparacionesSecuencial,
                    b.ComparacionesIndexado,
                    b.FactorAceleracion));
            }

            return sb.ToString();
        }
    }
}
