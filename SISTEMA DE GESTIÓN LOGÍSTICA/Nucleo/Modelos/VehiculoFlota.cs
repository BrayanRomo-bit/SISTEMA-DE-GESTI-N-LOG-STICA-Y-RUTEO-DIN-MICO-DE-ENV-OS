using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class VehiculoFlota : IDisposable
    {
        private readonly ListaDinamicaEnlazada<PaqueteEnvio> _paquetesAsignados;
        private readonly ListaDinamicaEnlazada<string> _rastroVertices;
        private string[] _rutaVertices;
        private int _indicePasoActual;
        private bool _liberado;

        public string IdVehiculo { get; }
        public string Modelo { get; private set; }
        public string Placa { get; private set; }
        public double CapacidadPesoKg { get; }
        public double CapacidadVolumenM3 { get; }
        public double FactorAprovechamientoVolumen { get; }
        public double CapacidadVolumenUtilM3 => Math.Round(CapacidadVolumenM3 * FactorAprovechamientoVolumen, 3);
        public string IdNodoBase { get; set; }
        public string IdNodoActual { get; private set; }
        public EstadoVehiculo Estado { get; private set; }
        public bool EstaDisponible => Estado == EstadoVehiculo.Disponible;
        public string[] RutaVertices => (string[])_rutaVertices.Clone();
        public int IndicePasoActual => _indicePasoActual;
        public bool TieneRutaActiva => Estado == EstadoVehiculo.EnRuta && _rutaVertices.Length > 0;
        public bool PuedeAvanzarVertice => TieneRutaActiva && _indicePasoActual >= 0 && _indicePasoActual < _rutaVertices.Length - 1;
        public int UltimosPaquetesEntregados { get; private set; }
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
            ConfiguracionLogistica cfg = ConfiguracionLogistica.Actual;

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
            if (factorAprovechamientoVolumen < cfg.FactorAprovechamientoMinimo || factorAprovechamientoVolumen > 1.0)
            {
                throw new ArgumentOutOfRangeException(nameof(factorAprovechamientoVolumen), $"El factor de aprovechamiento volumetrico debe estar entre {cfg.FactorAprovechamientoMinimo:F2} y 1.00.");
            }

            IdVehiculo = idVehiculo.Trim().ToUpperInvariant();
            Modelo = modelo.Trim();
            Placa = placa.Trim().ToUpperInvariant();
            CapacidadPesoKg = capacidadPesoKg;
            CapacidadVolumenM3 = capacidadVolumenM3;
            FactorAprovechamientoVolumen = factorAprovechamientoVolumen;
            IdNodoBase = string.IsNullOrWhiteSpace(idNodoBase) ? cfg.NodoOrigenPorDefecto : idNodoBase.Trim().ToUpperInvariant();
            IdNodoActual = IdNodoBase;
            Estado = EstadoVehiculo.Disponible;
            _paquetesAsignados = new ListaDinamicaEnlazada<PaqueteEnvio>();
            _rastroVertices = new ListaDinamicaEnlazada<string>();
            _rastroVertices.AgregarAlFinal(IdNodoActual);
            _rutaVertices = Array.Empty<string>();
            _indicePasoActual = -1;
        }

        public static VehiculoFlota CrearDesdeEstandar(
            string idVehiculo,
            string placa,
            TipoCamionEstandar tipo,
            string idNodoBase,
            double? factorAprovechamientoVolumen = null)
        {
            EspecificacionCamion spec = EspecificacionCamion.Obtener(tipo);
            double factor = factorAprovechamientoVolumen ?? ConfiguracionLogistica.Actual.FactorAprovechamientoVolumen;
            return new VehiculoFlota(
                idVehiculo,
                spec.Descripcion,
                placa,
                spec.CapacidadPesoKg,
                spec.CapacidadVolumenM3,
                idNodoBase,
                factor);
        }

        public bool PuedeCargar(PaqueteEnvio paquete)
        {
            ValidarNoLiberado();
            if (paquete == null)
            {
                throw new ArgumentNullException(nameof(paquete));
            }
            if (!EstaDisponible)
            {
                return false;
            }

            double tol = ConfiguracionLogistica.Actual.ToleranciaCapacidad;
            return (PesoActualKg + paquete.PesoKg) <= CapacidadPesoKg + tol
                && (VolumenActualM3 + paquete.VolumenM3) <= CapacidadVolumenUtilM3 + tol;
        }

        public void CargarPaquete(PaqueteEnvio paquete)
        {
            ValidarNoLiberado();
            if (!EstaDisponible)
            {
                throw new InvalidOperationException($"El vehiculo '{IdVehiculo}' no esta disponible (estado actual: {Estado}).");
            }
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

        public void EnviarARuta(string[]? rutaVertices = null)
        {
            ValidarNoLiberado();
            if (Estado != EstadoVehiculo.Disponible)
            {
                throw new InvalidOperationException($"El vehiculo '{IdVehiculo}' no puede salir a ruta desde el estado {Estado}.");
            }
            if (CantidadPaquetes == 0)
            {
                throw new InvalidOperationException($"El vehiculo '{IdVehiculo}' no tiene paquetes asignados para despachar.");
            }

            if (rutaVertices != null && rutaVertices.Length > 0)
            {
                string[] limpia = new string[rutaVertices.Length];
                for (int i = 0; i < rutaVertices.Length; i++)
                {
                    limpia[i] = rutaVertices[i].Trim().ToUpperInvariant();
                }
                _rutaVertices = limpia;
                _indicePasoActual = 0;
                IdNodoActual = _rutaVertices[0];
            }
            else
            {
                _rutaVertices = new[] { IdNodoActual };
                _indicePasoActual = 0;
            }

            _rastroVertices.Limpiar();
            _rastroVertices.AgregarAlFinal(IdNodoActual);
            Estado = EstadoVehiculo.EnRuta;
        }

        public bool AvanzarSiguienteVertice()
        {
            ValidarNoLiberado();
            if (!PuedeAvanzarVertice)
            {
                return false;
            }

            _indicePasoActual++;
            IdNodoActual = _rutaVertices[_indicePasoActual];
            _rastroVertices.AgregarAlFinal(IdNodoActual);
            UltimosPaquetesEntregados = DescargarPaquetesEnDestino(IdNodoActual);
            return true;
        }

        public int DescargarPaquetesEnDestino(string idNodoDestino)
        {
            ValidarNoLiberado();
            if (string.IsNullOrWhiteSpace(idNodoDestino))
            {
                return 0;
            }

            string destinoNormalizado = idNodoDestino.Trim().ToUpperInvariant();
            int entregados = _paquetesAsignados.EliminarTodosLosQueCumplan(
                p => string.Equals(p.IdNodoDestino, destinoNormalizado, StringComparison.OrdinalIgnoreCase));

            if (entregados > 0)
            {
                RecalcularTotalesCarga();
            }

            return entregados;
        }

        private void RecalcularTotalesCarga()
        {
            PaqueteEnvio[] restantes = _paquetesAsignados.CopiarAArreglo();
            double peso = 0;
            double pesoVol = 0;
            double vol = 0;
            double costo = 0;

            for (int i = 0; i < restantes.Length; i++)
            {
                peso += restantes[i].PesoKg;
                pesoVol += restantes[i].PesoVolumetricoKg;
                vol += restantes[i].VolumenM3;
                costo += restantes[i].CostoEnvioMxn;
            }

            PesoActualKg = Math.Round(peso, 3);
            PesoVolumetricoActualKg = Math.Round(pesoVol, 3);
            VolumenActualM3 = Math.Round(vol, 4);
            CostoTotalCargaMxn = Math.Round(costo, 2);
        }

        public string[] ObtenerRastroVertices()
        {
            ValidarNoLiberado();
            return _rastroVertices.CopiarAArreglo();
        }

        public string ObtenerRutaFormateada()
        {
            ValidarNoLiberado();
            if (_rutaVertices.Length == 0)
            {
                return "Sin ruta";
            }

            string[] partes = new string[_rutaVertices.Length];
            for (int i = 0; i < _rutaVertices.Length; i++)
            {
                partes[i] = i == _indicePasoActual && Estado == EstadoVehiculo.EnRuta
                    ? $"[{_rutaVertices[i]}]"
                    : _rutaVertices[i];
            }

            string ruta = string.Join(" -> ", partes);
            return Estado == EstadoVehiculo.EnRuta
                ? $"{ruta} ({_indicePasoActual + 1}/{_rutaVertices.Length})"
                : ruta;
        }

        public string ObtenerRastroFormateado()
        {
            ValidarNoLiberado();
            string[] rastro = _rastroVertices.CopiarAArreglo();
            return rastro.Length == 0 ? IdNodoActual : string.Join(" -> ", rastro);
        }

        public void CompletarRutaYRegresar(string? nuevoNodoActual = null)
        {
            ValidarNoLiberado();
            if (Estado != EstadoVehiculo.EnRuta)
            {
                throw new InvalidOperationException($"El vehiculo '{IdVehiculo}' no se encuentra en ruta.");
            }

            DescargarTodo();
            if (!string.IsNullOrWhiteSpace(nuevoNodoActual))
            {
                IdNodoActual = nuevoNodoActual.Trim().ToUpperInvariant();
            }
            _rutaVertices = Array.Empty<string>();
            _indicePasoActual = -1;
            _rastroVertices.Limpiar();
            _rastroVertices.AgregarAlFinal(IdNodoActual);
            Estado = EstadoVehiculo.Disponible;
        }

        public void EstablecerEnReparacion(bool enReparacion)
        {
            ValidarNoLiberado();
            if (Estado == EstadoVehiculo.EnRuta)
            {
                throw new InvalidOperationException($"El vehiculo '{IdVehiculo}' esta en ruta; primero debe completar o retornar su viaje.");
            }

            Estado = enReparacion ? EstadoVehiculo.EnReparacion : EstadoVehiculo.Disponible;
        }

        public void MoverANodo(string idNodo)
        {
            ValidarNoLiberado();
            if (string.IsNullOrWhiteSpace(idNodo))
            {
                throw new ArgumentException("El nodo de ubicacion es obligatorio.", nameof(idNodo));
            }
            if (Estado == EstadoVehiculo.EnRuta)
            {
                throw new InvalidOperationException($"No se puede reubicar '{IdVehiculo}' mientras esta en ruta.");
            }

            IdNodoActual = idNodo.Trim().ToUpperInvariant();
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
                _rastroVertices.Dispose();
                _rutaVertices = Array.Empty<string>();
                _indicePasoActual = -1;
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
            return $"{IdVehiculo} [{Estado} @ {IdNodoActual}] - {Modelo} ({PesoActualKg:F1}/{CapacidadPesoKg:F1} kg)";
        }
    }
}
