namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public readonly struct CotizacionVolumetrica
    {
        public double VolumenM3 { get; }
        public double PesoVolumetricoKg { get; }
        public double PesoFacturableKg { get; }
        public string BaseCobro { get; }
        public double CostoEnvioMxn { get; }

        public CotizacionVolumetrica(
            double volumenM3,
            double pesoVolumetricoKg,
            double pesoFacturableKg,
            string baseCobro,
            double costoEnvioMxn)
        {
            VolumenM3 = volumenM3;
            PesoVolumetricoKg = pesoVolumetricoKg;
            PesoFacturableKg = pesoFacturableKg;
            BaseCobro = baseCobro;
            CostoEnvioMxn = costoEnvioMxn;
        }
    }

    public sealed class PaqueteEnvio
    {
        private const double CmCubicosPorMetroCubico = 1000000.0;
        private const double CmPorMetro = 100.0;

        public static double PesoMaximoPaqueteKg => ConfiguracionLogistica.Actual.PesoMaximoPaqueteKg;
        public static double DimensionMaximaCm => ConfiguracionLogistica.Actual.DimensionMaximaCm;
        public static double VolumenMaximoPaqueteM3 => ConfiguracionLogistica.Actual.VolumenMaximoPaqueteM3;
        public static double FactorDivisorVolumetrico => ConfiguracionLogistica.Actual.FactorDivisorVolumetrico;
        public static double TarifaBaseMxnPorKg => ConfiguracionLogistica.Actual.TarifaBaseMxnPorKg;

        public string NumeroGuia { get; }
        public double PesoKg { get; }
        public double LargoCm { get; }
        public double AnchoCm { get; }
        public double AltoCm { get; }
        public double VolumenM3 { get; }
        public double PesoVolumetricoKg { get; }
        public double PesoFacturableKg { get; }
        public string BaseCobro { get; }
        public double CostoEnvioMxn { get; }
        public int CodigoPostalDestino { get; }
        public NivelUrgencia Urgencia { get; }
        public string IdNodoOrigen { get; }
        public string IdNodoDestino { get; }

        public PaqueteEnvio(
            string numeroGuia,
            double pesoKg,
            double volumenM3,
            int codigoPostalDestino,
            NivelUrgencia urgencia,
            string idNodoDestino,
            string? idNodoOrigen = null)
        {
            ConfiguracionLogistica cfg = ConfiguracionLogistica.Actual;
            ValidarDatosBase(numeroGuia, pesoKg, codigoPostalDestino, cfg);

            if (volumenM3 <= 0 || double.IsNaN(volumenM3) || double.IsInfinity(volumenM3))
            {
                throw new ArgumentOutOfRangeException(nameof(volumenM3), "El volumen debe ser mayor que cero.");
            }
            if (volumenM3 > cfg.VolumenMaximoPaqueteM3)
            {
                throw new ArgumentOutOfRangeException(nameof(volumenM3), $"El volumen excede el maximo permitido por caja ({cfg.VolumenMaximoPaqueteM3:F3} m3).");
            }

            double ladoEquivalenteCm = Math.Round(Math.Cbrt(volumenM3) * CmPorMetro, 2);
            double pesoVol = Math.Round(volumenM3 * (CmCubicosPorMetroCubico / cfg.FactorDivisorVolumetrico), 3);
            double pesoFact = Math.Max(Math.Round(pesoKg, 3), pesoVol);
            string baseCobro = pesoVol > pesoKg ? "Volumetrico" : "Peso Real";

            NumeroGuia = numeroGuia.Trim().ToUpperInvariant();
            PesoKg = Math.Round(pesoKg, 3);
            LargoCm = ladoEquivalenteCm;
            AnchoCm = ladoEquivalenteCm;
            AltoCm = ladoEquivalenteCm;
            VolumenM3 = Math.Round(volumenM3, 4);
            PesoVolumetricoKg = pesoVol;
            PesoFacturableKg = pesoFact;
            BaseCobro = baseCobro;
            CostoEnvioMxn = CalcularCosto(pesoFact, urgencia, cfg);
            CodigoPostalDestino = codigoPostalDestino;
            Urgencia = urgencia;
            IdNodoOrigen = string.IsNullOrWhiteSpace(idNodoOrigen) ? cfg.NodoOrigenPorDefecto : idNodoOrigen.Trim().ToUpperInvariant();
            IdNodoDestino = string.IsNullOrWhiteSpace(idNodoDestino) ? cfg.NodoDestinoPorDefecto : idNodoDestino.Trim().ToUpperInvariant();
        }

        public PaqueteEnvio(
            string numeroGuia,
            double pesoKg,
            double largoCm,
            double anchoCm,
            double altoCm,
            int codigoPostalDestino,
            NivelUrgencia urgencia,
            string idNodoDestino,
            string? idNodoOrigen = null)
        {
            ConfiguracionLogistica cfg = ConfiguracionLogistica.Actual;
            ValidarDatosBase(numeroGuia, pesoKg, codigoPostalDestino, cfg);
            ValidarDimension(largoCm, nameof(largoCm), cfg);
            ValidarDimension(anchoCm, nameof(anchoCm), cfg);
            ValidarDimension(altoCm, nameof(altoCm), cfg);

            CotizacionVolumetrica cotizacion = CalcularCotizacion(pesoKg, largoCm, anchoCm, altoCm, urgencia);
            if (cotizacion.VolumenM3 > cfg.VolumenMaximoPaqueteM3)
            {
                throw new ArgumentOutOfRangeException(nameof(largoCm), $"El volumen de la caja excede el maximo permitido ({cfg.VolumenMaximoPaqueteM3:F3} m3).");
            }

            NumeroGuia = numeroGuia.Trim().ToUpperInvariant();
            PesoKg = Math.Round(pesoKg, 3);
            LargoCm = Math.Round(largoCm, 2);
            AnchoCm = Math.Round(anchoCm, 2);
            AltoCm = Math.Round(altoCm, 2);
            VolumenM3 = cotizacion.VolumenM3;
            PesoVolumetricoKg = cotizacion.PesoVolumetricoKg;
            PesoFacturableKg = cotizacion.PesoFacturableKg;
            BaseCobro = cotizacion.BaseCobro;
            CostoEnvioMxn = cotizacion.CostoEnvioMxn;
            CodigoPostalDestino = codigoPostalDestino;
            Urgencia = urgencia;
            IdNodoOrigen = string.IsNullOrWhiteSpace(idNodoOrigen) ? cfg.NodoOrigenPorDefecto : idNodoOrigen.Trim().ToUpperInvariant();
            IdNodoDestino = string.IsNullOrWhiteSpace(idNodoDestino) ? cfg.NodoDestinoPorDefecto : idNodoDestino.Trim().ToUpperInvariant();
        }

        public static CotizacionVolumetrica CalcularCotizacion(
            double pesoKg,
            double largoCm,
            double anchoCm,
            double altoCm,
            NivelUrgencia urgencia)
        {
            ConfiguracionLogistica cfg = ConfiguracionLogistica.Actual;
            double volumenM3 = Math.Round((largoCm * anchoCm * altoCm) / CmCubicosPorMetroCubico, 4);
            double pesoVol = Math.Round((largoCm * anchoCm * altoCm) / cfg.FactorDivisorVolumetrico, 3);
            double pesoReal = Math.Round(pesoKg, 3);
            double pesoFact = Math.Max(pesoReal, pesoVol);
            string baseCobro = pesoVol > pesoReal ? "Volumetrico" : "Peso Real";
            double costo = CalcularCosto(pesoFact, urgencia, cfg);

            return new CotizacionVolumetrica(volumenM3, pesoVol, pesoFact, baseCobro, costo);
        }

        private static void ValidarDatosBase(
            string numeroGuia,
            double pesoKg,
            int codigoPostalDestino,
            ConfiguracionLogistica cfg)
        {
            if (string.IsNullOrWhiteSpace(numeroGuia))
            {
                throw new ArgumentException("El numero de guia es obligatorio.", nameof(numeroGuia));
            }
            if (pesoKg <= 0 || double.IsNaN(pesoKg) || double.IsInfinity(pesoKg))
            {
                throw new ArgumentOutOfRangeException(nameof(pesoKg), "El peso debe ser mayor que cero.");
            }
            if (pesoKg > cfg.PesoMaximoPaqueteKg)
            {
                throw new ArgumentOutOfRangeException(nameof(pesoKg), $"El peso excede el limite maximo permitido por paquete ({cfg.PesoMaximoPaqueteKg:F0} kg).");
            }
            if (codigoPostalDestino < cfg.CodigoPostalMinimo || codigoPostalDestino > cfg.CodigoPostalMaximo)
            {
                throw new ArgumentOutOfRangeException(nameof(codigoPostalDestino), "El codigo postal destino es invalido.");
            }
        }

        private static void ValidarDimension(double valorCm, string nombreParametro, ConfiguracionLogistica cfg)
        {
            if (valorCm <= 0 || double.IsNaN(valorCm) || double.IsInfinity(valorCm))
            {
                throw new ArgumentOutOfRangeException(nombreParametro, "Las dimensiones de la caja deben ser mayores que cero.");
            }
            if (valorCm > cfg.DimensionMaximaCm)
            {
                throw new ArgumentOutOfRangeException(nombreParametro, $"Cada lado de la caja no puede superar {cfg.DimensionMaximaCm:F0} cm.");
            }
        }

        private static double CalcularCosto(double pesoFacturableKg, NivelUrgencia urgencia, ConfiguracionLogistica cfg)
        {
            double multiplicador = cfg.ObtenerMultiplicadorUrgencia(urgencia);
            return Math.Round(pesoFacturableKg * cfg.TarifaBaseMxnPorKg * multiplicador, 2);
        }

        public override string ToString()
        {
            return $"{NumeroGuia} ({IdNodoOrigen}->{IdNodoDestino}) | {PesoKg:F1} kg (Vol: {PesoVolumetricoKg:F1} kg) | ${CostoEnvioMxn:F2}";
        }
    }
}
