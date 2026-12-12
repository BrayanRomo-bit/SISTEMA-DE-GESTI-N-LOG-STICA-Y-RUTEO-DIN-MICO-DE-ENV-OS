using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Servicios
{
    public sealed class PlanificadorViajesDespacho
    {
        private sealed class AcumuladorViaje
        {
            public int CantidadPaquetes;
            public double PesoRealKg;
            public double PesoVolumetricoKg;
            public double PesoFacturableKg;
            public double VolumenM3;
            public double CostoMxn;
            public string PrimeraGuia = string.Empty;
            public string UltimaGuia = string.Empty;
        }

        public PlanViajesResultado PlanificarLoteHomogeneo(
            PaqueteEnvio[] paquetes,
            TipoCamionEstandar tipoCamion,
            string rutaOptima,
            double? factorAprovechamientoVolumen = null)
        {
            if (paquetes == null)
            {
                throw new ArgumentNullException(nameof(paquetes));
            }

            ConfiguracionLogistica cfg = ConfiguracionLogistica.Actual;
            double factor = factorAprovechamientoVolumen ?? cfg.FactorAprovechamientoVolumen;
            if (factor < cfg.FactorAprovechamientoMinimo || factor > 1.0)
            {
                throw new ArgumentOutOfRangeException(nameof(factorAprovechamientoVolumen), $"El factor de aprovechamiento debe estar entre {cfg.FactorAprovechamientoMinimo:F2} y 1.00.");
            }

            EspecificacionCamion spec = EspecificacionCamion.Obtener(tipoCamion);
            double capPeso = spec.CapacidadPesoKg;
            double capVolUtil = Math.Round(spec.CapacidadVolumenM3 * factor, 4);
            double tol = cfg.ToleranciaCapacidad;
            string rutaTexto = string.IsNullOrWhiteSpace(rutaOptima) ? "Ruta Directa" : rutaOptima.Trim();

            using ArregloDinamico<AcumuladorViaje> acumuladores = new ArregloDinamico<AcumuladorViaje>(8);

            int planificados = 0;
            int excedentes = 0;
            double totalPesoReal = 0;
            double totalPesoVol = 0;
            double totalPesoFact = 0;
            double totalVol = 0;
            double totalCosto = 0;

            for (int i = 0; i < paquetes.Length; i++)
            {
                PaqueteEnvio p = paquetes[i];
                if (p == null)
                {
                    continue;
                }

                if (p.PesoKg > capPeso + tol || p.VolumenM3 > capVolUtil + tol)
                {
                    excedentes++;
                    continue;
                }

                AcumuladorViaje? destino = null;
                if (acumuladores.Cantidad > 0)
                {
                    AcumuladorViaje actual = acumuladores[acumuladores.Cantidad - 1];
                    if ((actual.PesoRealKg + p.PesoKg) <= capPeso + tol
                        && (actual.VolumenM3 + p.VolumenM3) <= capVolUtil + tol)
                    {
                        destino = actual;
                    }
                }

                if (destino == null)
                {
                    destino = new AcumuladorViaje();
                    acumuladores.Agregar(destino);
                }

                if (destino.CantidadPaquetes == 0)
                {
                    destino.PrimeraGuia = p.NumeroGuia;
                }

                destino.UltimaGuia = p.NumeroGuia;
                destino.CantidadPaquetes++;
                destino.PesoRealKg += p.PesoKg;
                destino.PesoVolumetricoKg += p.PesoVolumetricoKg;
                destino.PesoFacturableKg += p.PesoFacturableKg;
                destino.VolumenM3 += p.VolumenM3;
                destino.CostoMxn += p.CostoEnvioMxn;

                planificados++;
                totalPesoReal += p.PesoKg;
                totalPesoVol += p.PesoVolumetricoKg;
                totalPesoFact += p.PesoFacturableKg;
                totalVol += p.VolumenM3;
                totalCosto += p.CostoEnvioMxn;
            }

            ViajeDespacho[] viajes = new ViajeDespacho[acumuladores.Cantidad];
            for (int i = 0; i < acumuladores.Cantidad; i++)
            {
                AcumuladorViaje a = acumuladores[i];
                double usoPeso = Math.Round((a.PesoRealKg / capPeso) * 100.0, 1);
                double usoVol = Math.Round((a.VolumenM3 / capVolUtil) * 100.0, 1);
                string limitante = usoPeso >= usoVol ? "Peso" : "Volumen";
                string resumenGuias = a.CantidadPaquetes == 1
                    ? a.PrimeraGuia
                    : $"{a.PrimeraGuia} .. {a.UltimaGuia} ({a.CantidadPaquetes} cajas)";

                viajes[i] = new ViajeDespacho(
                    i + 1,
                    rutaTexto,
                    a.CantidadPaquetes,
                    Math.Round(a.PesoRealKg, 2),
                    Math.Round(a.PesoVolumetricoKg, 2),
                    Math.Round(a.PesoFacturableKg, 2),
                    Math.Round(a.VolumenM3, 3),
                    usoPeso,
                    usoVol,
                    limitante,
                    Math.Round(a.CostoMxn, 2),
                    resumenGuias);
            }

            return new PlanViajesResultado(
                spec,
                factor,
                capVolUtil,
                rutaTexto,
                viajes,
                paquetes.Length,
                planificados,
                excedentes,
                Math.Round(totalPesoReal, 2),
                Math.Round(totalPesoVol, 2),
                Math.Round(totalPesoFact, 2),
                Math.Round(totalVol, 3),
                Math.Round(totalCosto, 2));
        }

        public string[] ConstruirRutaVertices(
            IGrafoPonderado grafo,
            IAlgoritmoRuteo motorDijkstra,
            IReconstructorRuta? reconstructorRuta,
            string idNodoInicio,
            string[] destinos)
        {
            if (grafo == null)
            {
                throw new ArgumentNullException(nameof(grafo));
            }
            if (motorDijkstra == null)
            {
                throw new ArgumentNullException(nameof(motorDijkstra));
            }
            if (string.IsNullOrWhiteSpace(idNodoInicio))
            {
                throw new ArgumentException("El nodo de inicio es obligatorio.", nameof(idNodoInicio));
            }

            string cursor = idNodoInicio.Trim().ToUpperInvariant();
            List<string> rutaCompleta = new List<string> { cursor };

            List<string> destinosPendientes = new List<string>();
            if (destinos != null)
            {
                for (int i = 0; i < destinos.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(destinos[i]))
                    {
                        continue;
                    }

                    string normalizado = destinos[i].Trim().ToUpperInvariant();
                    if (!string.Equals(normalizado, cursor, StringComparison.OrdinalIgnoreCase) &&
                        !destinosPendientes.Exists(d => string.Equals(d, normalizado, StringComparison.OrdinalIgnoreCase)))
                    {
                        destinosPendientes.Add(normalizado);
                    }
                }
            }

            while (destinosPendientes.Count > 0)
            {
                string? verticeAnterior = rutaCompleta.Count >= 2 ? rutaCompleta[rutaCompleta.Count - 2] : null;
                ResultadoDijkstra? mejorSinRetroceso = null;
                ResultadoDijkstra? mejorConRetroceso = null;

                for (int i = 0; i < destinosPendientes.Count; i++)
                {
                    string candidato = destinosPendientes[i];
                    try
                    {
                        ResultadoDijkstra tramo = motorDijkstra.CalcularRutaOptima(grafo, cursor, candidato, reconstructorRuta);
                        if (!tramo.EsAlcanzable || tramo.RutaNodos.Length <= 1)
                        {
                            continue;
                        }

                        bool retrocedeAlAnterior = verticeAnterior != null &&
                            string.Equals(tramo.RutaNodos[1], verticeAnterior, StringComparison.OrdinalIgnoreCase);

                        if (!retrocedeAlAnterior)
                        {
                            if (mejorSinRetroceso == null || tramo.DistanciaTotalKm < mejorSinRetroceso.DistanciaTotalKm)
                            {
                                mejorSinRetroceso = tramo;
                            }
                        }
                        else
                        {
                            if (mejorConRetroceso == null || tramo.DistanciaTotalKm < mejorConRetroceso.DistanciaTotalKm)
                            {
                                mejorConRetroceso = tramo;
                            }
                        }
                    }
                    catch
                    {
                        // Si un destino no existe en el grafo, continuamos con los demas
                    }
                }

                ResultadoDijkstra? elegido = mejorSinRetroceso ?? mejorConRetroceso;
                if (elegido == null)
                {
                    break;
                }

                for (int k = 1; k < elegido.RutaNodos.Length; k++)
                {
                    string vertice = elegido.RutaNodos[k];
                    rutaCompleta.Add(vertice);
                    destinosPendientes.RemoveAll(d => string.Equals(d, vertice, StringComparison.OrdinalIgnoreCase));
                }

                cursor = rutaCompleta[rutaCompleta.Count - 1];
            }

            return rutaCompleta.ToArray();
        }
    }
}
