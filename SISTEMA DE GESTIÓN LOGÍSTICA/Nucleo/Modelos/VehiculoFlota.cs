using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class VehiculoFlota : IDisposable
    {
        private readonly ListaDinamicaEnlazada<PaqueteEnvio> _paquetesAsignados;
        private bool _liberado;

        public string IdVehiculo { get; }
        public string Modelo { get; private set; }
        public string Placa { get; private set; }
        public double CapacidadPesoKg { get; }
        public double CapacidadVolumenM3 { get; }
        public double FactorAprovechamientoVolumen { get; }
        public double CapacidadVolumenUtilM3 => Math.Round(CapacidadVolumenM3 * FactorAprovechamientoVolumen, 3);
        public string IdNodoBase { get; set; }
        public double PesoActualKg { get; private set; }
        public double PesoVolumetricoActualKg { get; private set; }
        public double VolumenActualM3 { get; private set; }
        public double CostoTotalCargaMxn { get; private set; }
        public int CantidadPaquetes => _paquetesAsignados.Cantidad;
        public double PesoDisponibleKg => Math.Max(0, CapacidadPesoKg - PesoActualKg);
        public double VolumenDisponibleM3 => Math.Max(0, CapacidadVolumenUtilM3 - VolumenActualM3);
        public double PorcentajeUsoPeso => CapacidadPesoKg > 0 ? Math.Round((PesoActualKg / CapacidadPesoKg) * 100.0, 1) : 0;
        public double PorcentajeUsoVolumen => CapacidadVolumenUtilM3 > 0 ? Math.Round((VolumenActualM3 / CapacidadVolumenUtilM3) * 100.0, 1) : 0;

        public VehiculoFlota(
            string idVehiculo,
            string modelo,
            string placa,
            double capacidadPesoKg,
            double capacidadVolumenM3,
            string idNodoBase,
            double factorAprovechamientoVolumen = 1.0)
        {
            if (string.IsNullOrWhiteSpace(idVehiculo))
            {
                throw new ArgumentException("El identificador del vehiculo es obligatorio.", nameof(idVehiculo));
            }
            if (string.IsNullOrWhiteSpace(modelo))
            {
                throw new ArgumentException("El modelo del vehiculo es obligatorio.", nameof(modelo));
            }
            if (string.IsNullOrWhiteSpace(placa))
            {
                throw new ArgumentException("La placa del vehiculo es obligatoria.", nameof(placa));
            }
            if (capacidadPesoKg <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacidadPesoKg), "La capacidad de peso debe ser positiva.");
            }
            if (capacidadVolumenM3 <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacidadVolumenM3), "La capacidad de volumen debe ser positiva.");
            }
            if (factorAprovechamientoVolumen < 0.50 || factorAprovechamientoVolumen > 1.0)
            {
                throw new ArgumentOutOfRangeException(nameof(factorAprovechamientoVolumen), "El factor de aprovechamiento volumetrico debe estar entre 0.50 y 1.00.");
            }

            IdVehiculo = idVehiculo.Trim().ToUpperInvariant();
            Modelo = modelo.Trim();
            Placa = placa.Trim().ToUpperInvariant();
            CapacidadPesoKg = capacidadPesoKg;
            CapacidadVolumenM3 = capacidadVolumenM3;
            FactorAprovechamientoVolumen = factorAprovechamientoVolumen;
            IdNodoBase = string.IsNullOrWhiteSpace(idNodoBase) ? "ALM-01" : idNodoBase.Trim().ToUpperInvariant();
            _paquetesAsignados = new ListaDinamicaEnlazada<PaqueteEnvio>();
        }

        public static VehiculoFlota CrearDesdeEstandar(
            string idVehiculo,
            string placa,
            TipoCamionEstandar tipo,
            string idNodoBase,
            double factorAprovechamientoVolumen = 0.85)
        {
            EspecificacionCamion spec = EspecificacionCamion.Obtener(tipo);
            return new VehiculoFlota(
                idVehiculo,
                spec.Descripcion,
                placa,
                spec.CapacidadPesoKg,
                spec.CapacidadVolumenM3,
                idNodoBase,
                factorAprovechamientoVolumen);
        }

        public bool PuedeCargar(PaqueteEnvio paquete)
        {
            ValidarNoLiberado();
            if (paquete == null)
            {
                throw new ArgumentNullException(nameof(paquete));
            }

            return (PesoActualKg + paquete.PesoKg) <= CapacidadPesoKg + 0.0001
                && (VolumenActualM3 + paquete.VolumenM3) <= CapacidadVolumenUtilM3 + 0.0001;
        }

        public void CargarPaquete(PaqueteEnvio paquete)
        {
            ValidarNoLiberado();
            if (!PuedeCargar(paquete))
            {
                throw new InvalidOperationException($"El vehiculo '{IdVehiculo}' no tiene capacidad suficiente para el paquete '{paquete.NumeroGuia}'.");
            }

            _paquetesAsignados.AgregarAlFinal(paquete);
            PesoActualKg = Math.Round(PesoActualKg + paquete.PesoKg, 3);
            PesoVolumetricoActualKg = Math.Round(PesoVolumetricoActualKg + paquete.PesoVolumetricoKg, 3);
            VolumenActualM3 = Math.Round(VolumenActualM3 + paquete.VolumenM3, 4);
            CostoTotalCargaMxn = Math.Round(CostoTotalCargaMxn + paquete.CostoEnvioMxn, 2);
        }

        public PaqueteEnvio[] ObtenerPaquetesAsignados()
        {
            ValidarNoLiberado();
            return _paquetesAsignados.CopiarAArreglo();
        }

        public void DescargarTodo()
        {
            ValidarNoLiberado();
            _paquetesAsignados.Limpiar();
            PesoActualKg = 0;
            PesoVolumetricoActualKg = 0;
            VolumenActualM3 = 0;
            CostoTotalCargaMxn = 0;
        }

        public void Dispose()
        {
            if (!_liberado)
            {
                _paquetesAsignados.Dispose();
                PesoActualKg = 0;
                PesoVolumetricoActualKg = 0;
                VolumenActualM3 = 0;
                CostoTotalCargaMxn = 0;
                _liberado = true;
            }
        }

        private void ValidarNoLiberado()
        {
            if (_liberado)
            {
                throw new ObjectDisposedException(nameof(VehiculoFlota));
            }
        }

        public override string ToString()
        {
            return $"{IdVehiculo} - {Modelo} ({PesoActualKg:F1}/{CapacidadPesoKg:F1} kg | {VolumenActualM3:F2}/{CapacidadVolumenUtilM3:F2} m3 util)";
        }
    }
}
