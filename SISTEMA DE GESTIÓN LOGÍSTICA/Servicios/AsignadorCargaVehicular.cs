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

        public ResultadoAsignacion AsignarPaqueteIndividual(
            PaqueteEnvio paquete,
            IPilaAuditoria? pilaAuditoria = null)
        {
            if (paquete == null)
            {
                throw new ArgumentNullException(nameof(paquete));
            }

            VehiculoFlota[] flota = _gestorFlota.ObtenerFlota();
            if (flota.Length == 0)
            {
                return new ResultadoAsignacion(
                    paquete.NumeroGuia,
                    paquete.Urgencia,
                    paquete.PesoKg,
                    paquete.VolumenM3,
                    false,
                    "SIN-VEHICULO",
                    "No existen vehiculos disponibles en la flota.",
                    paquete.PesoVolumetricoKg,
                    paquete.PesoFacturableKg,
                    paquete.BaseCobro,
                    paquete.CostoEnvioMxn);
            }

            VehiculoFlota? mejorCandidato = SeleccionarVehiculoOptimo(flota, paquete);

            if (mejorCandidato == null)
            {
                return new ResultadoAsignacion(
                    paquete.NumeroGuia,
                    paquete.Urgencia,
                    paquete.PesoKg,
                    paquete.VolumenM3,
                    false,
                    "PENDIENTE",
                    "Capacidad insuficiente en toda la flota para el peso o volumen requerido.",
                    paquete.PesoVolumetricoKg,
                    paquete.PesoFacturableKg,
                    paquete.BaseCobro,
                    paquete.CostoEnvioMxn);
            }

            mejorCandidato.CargarPaquete(paquete);
            pilaAuditoria?.Registrar(new RegistroAuditoria(
                TipoOperacionAuditoria.CambioEstado,
                paquete.NumeroGuia,
                EstadoPedido.EnCola,
                EstadoPedido.Asignado,
                $"Asignado a {mejorCandidato.IdVehiculo} ({paquete.PesoKg:F1} kg real / {paquete.PesoVolumetricoKg:F1} kg vol. | ${paquete.CostoEnvioMxn:F2})"));

            return new ResultadoAsignacion(
                paquete.NumeroGuia,
                paquete.Urgencia,
                paquete.PesoKg,
                paquete.VolumenM3,
                true,
                mejorCandidato.IdVehiculo,
                $"Cobro por {paquete.BaseCobro} ({paquete.PesoFacturableKg:F1} kg | ${paquete.CostoEnvioMxn:N2}) - {mejorCandidato.PorcentajeUsoPeso:F1}% peso.",
                paquete.PesoVolumetricoKg,
                paquete.PesoFacturableKg,
                paquete.BaseCobro,
                paquete.CostoEnvioMxn);
        }

        private static VehiculoFlota? SeleccionarVehiculoOptimo(VehiculoFlota[] flota, PaqueteEnvio paquete)
        {
            VehiculoFlota? mejor = null;
            double menorResiduoPeso = double.PositiveInfinity;

            for (int i = 0; i < flota.Length; i++)
            {
                VehiculoFlota candidato = flota[i];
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
