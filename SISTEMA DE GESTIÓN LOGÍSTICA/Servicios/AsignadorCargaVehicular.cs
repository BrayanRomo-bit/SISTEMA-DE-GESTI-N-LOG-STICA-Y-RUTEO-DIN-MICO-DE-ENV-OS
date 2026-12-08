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
            if (colaPrioridad == null)
            {
                throw new ArgumentNullException(nameof(colaPrioridad));
            }

            using ArregloDinamico<ResultadoAsignacion> resultados = new ArregloDinamico<ResultadoAsignacion>(
                Math.Max(8, colaPrioridad.Cantidad));

            while (!colaPrioridad.EstaVacia)
            {
                PaqueteEnvio siguiente = colaPrioridad.Desencolar();
                ResultadoAsignacion resultado = AsignarPaqueteIndividual(siguiente, pilaAuditoria);
                resultados.Agregar(resultado);
            }

            return resultados.CopiarAArreglo();
        }

        public ResultadoAsignacion[] ProcesarDespachoPorRuta(
            IColaPrioridadDespacho colaPrioridad,
            ResultadoDijkstra rutaOptima,
            IPilaAuditoria? pilaAuditoria = null)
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
            using ArregloDinamico<PaqueteEnvio> retenidos = new ArregloDinamico<PaqueteEnvio>(Math.Max(8, colaPrioridad.Cantidad));
            using ArregloDinamico<ResultadoAsignacion> resultados = new ArregloDinamico<ResultadoAsignacion>(Math.Max(8, colaPrioridad.Cantidad));

            while (!colaPrioridad.EstaVacia)
            {
                PaqueteEnvio paquete = colaPrioridad.Desencolar();
                bool coincideOrigen = string.Equals(paquete.IdNodoOrigen, origenRuta, StringComparison.OrdinalIgnoreCase);
                bool coincideParadaRuta = PerteneceAParadaDeRuta(paquete.IdNodoDestino, rutaOptima.RutaNodos);

                if (!coincideOrigen || !coincideParadaRuta)
                {
                    retenidos.Agregar(paquete);
                    continue;
                }

                ResultadoAsignacion resultado = AsignarPaqueteConFiltro(paquete, origenRuta, pilaAuditoria);
                resultados.Agregar(resultado);
            }

            for (int i = 0; i < retenidos.Cantidad; i++)
            {
                colaPrioridad.Encolar(retenidos[i]);
            }

            return resultados.CopiarAArreglo();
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
                $"Asignado a {mejorCandidato.IdVehiculo} @ {mejorCandidato.IdNodoActual} ({paquete.PesoKg:F1} kg / ${paquete.CostoEnvioMxn:F2})"));

            return new ResultadoAsignacion(
                paquete.NumeroGuia,
                paquete.Urgencia,
                paquete.PesoKg,
                paquete.VolumenM3,
                true,
                mejorCandidato.IdVehiculo,
                $"Cobro {paquete.BaseCobro} ({paquete.PesoFacturableKg:F1} kg | ${paquete.CostoEnvioMxn:N2}) - {mejorCandidato.PorcentajeUsoPeso:F1}% peso.",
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
            double menorResiduoPeso = double.PositiveInfinity;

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

                double residuo = candidato.PesoDisponibleKg - paquete.PesoKg;
                if (residuo < menorResiduoPeso)
                {
                    menorResiduoPeso = residuo;
                    mejor = candidato;
                }
            }

            return mejor;
        }
    }
}
