using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Servicios
{
    public sealed class AsignadorCargaVehicular : IAsignadorCarga
    {
        private readonly GestorFlotaVehicular _gestorFlota;

        public AsignadorCargaVehicular(GestorFlotaVehicular gestorFlota)
        {
            _gestorFlota = gestorFlota ?? throw new ArgumentNullException(nameof(gestorFlota));
        }

        public ResultadoAsignacion[] ProcesarColaDespacho(
            IColaPrioridadDespacho colaPrioridad,
            IPilaAuditoria? pilaAuditoria = null)
        {
            return ProcesarColaDespacho(colaPrioridad, PrioridadReparto.UrgenciaFifo, pilaAuditoria);
        }

        public ResultadoAsignacion[] ProcesarColaDespacho(
            IColaPrioridadDespacho colaPrioridad,
            PrioridadReparto prioridadReparto,
            IPilaAuditoria? pilaAuditoria = null)
        {
            if (colaPrioridad == null)
            {
                throw new ArgumentNullException(nameof(colaPrioridad));
            }

            using ArregloDinamico<PaqueteEnvio> lote = new ArregloDinamico<PaqueteEnvio>(Math.Max(8, colaPrioridad.Cantidad));
            while (!colaPrioridad.EstaVacia)
            {
                lote.Agregar(colaPrioridad.Desencolar());
            }

            PaqueteEnvio[] ordenados = lote.CopiarAArreglo();
            OrdenarPorPrioridadReparto(ordenados, prioridadReparto);

            ResultadoAsignacion[] resultados = new ResultadoAsignacion[ordenados.Length];
            for (int i = 0; i < ordenados.Length; i++)
            {
                resultados[i] = AsignarPaqueteConFiltro(ordenados[i], null, pilaAuditoria);
            }

            return resultados;
        }

        public ResultadoAsignacion[] ProcesarDespachoPorRuta(
            IColaPrioridadDespacho colaPrioridad,
            ResultadoDijkstra rutaOptima,
            IPilaAuditoria? pilaAuditoria = null,
            PrioridadReparto prioridadReparto = PrioridadReparto.UrgenciaFifo)
        {
            if (colaPrioridad == null)
            {
                throw new ArgumentNullException(nameof(colaPrioridad));
            }
            if (rutaOptima == null)
            {
                throw new ArgumentNullException(nameof(rutaOptima));
            }
            if (!rutaOptima.EsAlcanzable || rutaOptima.RutaNodos.Length == 0)
            {
                throw new InvalidOperationException("La ruta seleccionada no es alcanzable para despachar paquetes.");
            }

            string origenRuta = rutaOptima.IdOrigen.Trim().ToUpperInvariant();
            using ArregloDinamico<PaqueteEnvio> elegibles = new ArregloDinamico<PaqueteEnvio>(Math.Max(8, colaPrioridad.Cantidad));
            using ArregloDinamico<PaqueteEnvio> retenidos = new ArregloDinamico<PaqueteEnvio>(Math.Max(8, colaPrioridad.Cantidad));

            while (!colaPrioridad.EstaVacia)
            {
                PaqueteEnvio paquete = colaPrioridad.Desencolar();
                bool coincideOrigen = string.Equals(paquete.IdNodoOrigen, origenRuta, StringComparison.OrdinalIgnoreCase);
                bool coincideParadaRuta = PerteneceAParadaDeRuta(paquete.IdNodoDestino, rutaOptima.RutaNodos);

                if (coincideOrigen && coincideParadaRuta)
                {
                    elegibles.Agregar(paquete);
                }
                else
                {
                    retenidos.Agregar(paquete);
                }
            }

            for (int i = 0; i < retenidos.Cantidad; i++)
            {
                colaPrioridad.Encolar(retenidos[i]);
            }

            PaqueteEnvio[] ordenados = elegibles.CopiarAArreglo();
            OrdenarPorPrioridadReparto(ordenados, prioridadReparto);

            ResultadoAsignacion[] resultados = new ResultadoAsignacion[ordenados.Length];
            for (int i = 0; i < ordenados.Length; i++)
            {
                resultados[i] = AsignarPaqueteConFiltro(ordenados[i], origenRuta, pilaAuditoria);
            }

            return resultados;
        }

        public ResultadoAsignacion AsignarPaqueteIndividual(
            PaqueteEnvio paquete,
            IPilaAuditoria? pilaAuditoria = null)
        {
            return AsignarPaqueteConFiltro(paquete, null, pilaAuditoria);
        }

        private ResultadoAsignacion AsignarPaqueteConFiltro(
            PaqueteEnvio paquete,
            string? idNodoOrigenRequerido,
            IPilaAuditoria? pilaAuditoria)
        {
            if (paquete == null)
            {
                throw new ArgumentNullException(nameof(paquete));
            }

            VehiculoFlota[] flota = _gestorFlota.ObtenerFlota();
            if (flota.Length == 0)
            {
                return CrearResultadoRechazado(paquete, "SIN-VEHICULO", "No existen vehiculos disponibles en la flota.");
            }

            VehiculoFlota? mejorCandidato = SeleccionarVehiculoOptimo(flota, paquete, idNodoOrigenRequerido);

            if (mejorCandidato == null)
            {
                string motivo = string.IsNullOrWhiteSpace(idNodoOrigenRequerido)
                    ? "Sin vehiculo disponible con capacidad suficiente para el peso o volumen requerido."
                    : $"Sin vehiculo disponible en '{idNodoOrigenRequerido}' con capacidad suficiente.";
                return CrearResultadoRechazado(paquete, "PENDIENTE", motivo);
            }

            mejorCandidato.CargarPaquete(paquete);
            pilaAuditoria?.Registrar(new RegistroAuditoria(
                TipoOperacionAuditoria.CambioEstado,
                paquete.NumeroGuia,
                EstadoPedido.EnCola,
                EstadoPedido.Asignado,
                $"Asignado a {mejorCandidato.IdVehiculo} @ {mejorCandidato.IdNodoActual} ({paquete.PesoKg:F1} kg / {paquete.VolumenM3:F2} m3 | ${paquete.CostoEnvioMxn:F2})"));

            return new ResultadoAsignacion(
                paquete.NumeroGuia,
                paquete.Urgencia,
                paquete.PesoKg,
                paquete.VolumenM3,
                true,
                mejorCandidato.IdVehiculo,
                $"Cobro {paquete.BaseCobro} ({paquete.PesoFacturableKg:F1} kg | ${paquete.CostoEnvioMxn:N2}) - Uso {mejorCandidato.PorcentajeUsoPeso:F1}% peso / {mejorCandidato.PorcentajeUsoVolumen:F1}% vol.",
                paquete.PesoVolumetricoKg,
                paquete.PesoFacturableKg,
                paquete.BaseCobro,
                paquete.CostoEnvioMxn);
        }

        private static ResultadoAsignacion CrearResultadoRechazado(
            PaqueteEnvio paquete,
            string codigoEstado,
            string observacion)
        {
            return new ResultadoAsignacion(
                paquete.NumeroGuia,
                paquete.Urgencia,
                paquete.PesoKg,
                paquete.VolumenM3,
                false,
                codigoEstado,
                observacion,
                paquete.PesoVolumetricoKg,
                paquete.PesoFacturableKg,
                paquete.BaseCobro,
                paquete.CostoEnvioMxn);
        }

        private static void OrdenarPorPrioridadReparto(PaqueteEnvio[] paquetes, PrioridadReparto prioridad)
        {
            if (prioridad == PrioridadReparto.UrgenciaFifo || paquetes.Length < 2)
            {
                return;
            }

            for (int i = 1; i < paquetes.Length; i++)
            {
                PaqueteEnvio actual = paquetes[i];
                int j = i - 1;
                while (j >= 0 && TieneMayorPrioridad(actual, paquetes[j], prioridad))
                {
                    paquetes[j + 1] = paquetes[j];
                    j--;
                }
                paquetes[j + 1] = actual;
            }
        }

        private static bool TieneMayorPrioridad(PaqueteEnvio a, PaqueteEnvio b, PrioridadReparto prioridad)
        {
            int rangoA = RangoUrgencia(a.Urgencia);
            int rangoB = RangoUrgencia(b.Urgencia);

            return prioridad switch
            {
                PrioridadReparto.UrgenciaYMayorPeso => rangoA != rangoB ? rangoA < rangoB : a.PesoKg > b.PesoKg,
                PrioridadReparto.UrgenciaYMayorVolumen => rangoA != rangoB ? rangoA < rangoB : a.VolumenM3 > b.VolumenM3,
                PrioridadReparto.PesoYVolumenCombinado => Math.Abs(a.PesoFacturableKg - b.PesoFacturableKg) > 0.001
                    ? a.PesoFacturableKg > b.PesoFacturableKg
                    : rangoA < rangoB,
                _ => false
            };
        }

        private static int RangoUrgencia(NivelUrgencia urgencia)
        {
            return urgencia switch
            {
                NivelUrgencia.Express => 0,
                NivelUrgencia.Prioritario => 1,
                _ => 2
            };
        }

        private static bool PerteneceAParadaDeRuta(string idDestino, string[] nodosRuta)
        {
            for (int i = 1; i < nodosRuta.Length; i++)
            {
                if (string.Equals(nodosRuta[i], idDestino, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static VehiculoFlota? SeleccionarVehiculoOptimo(
            VehiculoFlota[] flota,
            PaqueteEnvio paquete,
            string? idNodoOrigenRequerido)
        {
            VehiculoFlota? mejor = null;
            double menorResiduoCombinado = double.PositiveInfinity;

            for (int i = 0; i < flota.Length; i++)
            {
                VehiculoFlota candidato = flota[i];
                if (!candidato.EstaDisponible)
                {
                    continue;
                }
                if (!string.IsNullOrWhiteSpace(idNodoOrigenRequerido)
                    && !string.Equals(candidato.IdNodoActual, idNodoOrigenRequerido, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                if (!candidato.PuedeCargar(paquete))
                {
                    continue;
                }

                double residuoPesoNorm = (candidato.PesoDisponibleKg - paquete.PesoKg) / candidato.CapacidadPesoKg;
                double residuoVolNorm = (candidato.VolumenDisponibleM3 - paquete.VolumenM3) / candidato.CapacidadVolumenUtilM3;
                double residuoCombinado = residuoPesoNorm + residuoVolNorm;

                if (residuoCombinado < menorResiduoCombinado)
                {
                    menorResiduoCombinado = residuoCombinado;
                    mejor = candidato;
                }
            }

            return mejor;
        }
    }
}
