namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class PaqueteEnvio
    {
        public const double PesoMaximoPaqueteKg = 1000.0;
        public const double DimensionMaximaCm = 240.0;
        public const double VolumenMaximoPaqueteM3 = 13.824;
        public const double FactorDivisorVolumetrico = 5000.0;
        public const double TarifaBaseMxnPorKg = 18.0;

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
        public string IdNodoDestino { get; }

        public PaqueteEnvio(
            string numeroGuia,
            double pesoKg,
            double volumenM3,
            int codigoPostalDestino,
            NivelUrgencia urgencia,
            string idNodoDestino)
        {
            ValidarDatosBase(numeroGuia, pesoKg, codigoPostalDestino);
            if (volumenM3 <= 0 || double.IsNaN(volumenM3) || double.IsInfinity(volumenM3))
            {
                throw new ArgumentOutOfRangeException(nameof(volumenM3), "El volumen debe ser mayor que cero.");
            }
            if (volumenM3 > VolumenMaximoPaqueteM3)
            {
                throw new ArgumentOutOfRangeException(nameof(volumenM3), $"El volumen excede el maximo permitido por caja ({VolumenMaximoPaqueteM3:F3} m3).");
            }

            double ladoEquivalenteCm = Math.Round(Math.Cbrt(volumenM3) * 100.0, 2);

            NumeroGuia = numeroGuia.Trim().ToUpperInvariant();
            PesoKg = Math.Round(pesoKg, 3);
            LargoCm = ladoEquivalenteCm;
            AnchoCm = ladoEquivalenteCm;
            AltoCm = ladoEquivalenteCm;
            VolumenM3 = Math.Round(volumenM3, 4);
            PesoVolumetricoKg = Math.Round(volumenM3 * (1000000.0 / FactorDivisorVolumetrico), 3);
            PesoFacturableKg = Math.Max(PesoKg, PesoVolumetricoKg);
            BaseCobro = PesoVolumetricoKg > PesoKg ? "Volumetrico" : "Peso Real";
            CostoEnvioMxn = CalcularCosto(PesoFacturableKg, urgencia);
            CodigoPostalDestino = codigoPostalDestino;
            Urgencia = urgencia;
            IdNodoDestino = string.IsNullOrWhiteSpace(idNodoDestino) ? "DOM-01" : idNodoDestino.Trim().ToUpperInvariant();
        }

        public PaqueteEnvio(
            string numeroGuia,
            double pesoKg,
            double largoCm,
            double anchoCm,
            double altoCm,
            int codigoPostalDestino,
            NivelUrgencia urgencia,
            string idNodoDestino)
        {
            ValidarDatosBase(numeroGuia, pesoKg, codigoPostalDestino);
            ValidarDimension(largoCm, nameof(largoCm));
            ValidarDimension(anchoCm, nameof(anchoCm));
            ValidarDimension(altoCm, nameof(altoCm));

            double volumenCalculado = (largoCm * anchoCm * altoCm) / 1000000.0;
            if (volumenCalculado > VolumenMaximoPaqueteM3)
            {
                throw new ArgumentOutOfRangeException(nameof(largoCm), $"El volumen de la caja excede el maximo permitido ({VolumenMaximoPaqueteM3:F3} m3).");
            }

            NumeroGuia = numeroGuia.Trim().ToUpperInvariant();
            PesoKg = Math.Round(pesoKg, 3);
            LargoCm = Math.Round(largoCm, 2);
            AnchoCm = Math.Round(anchoCm, 2);
            AltoCm = Math.Round(altoCm, 2);
            VolumenM3 = Math.Round(volumenCalculado, 4);
            PesoVolumetricoKg = Math.Round((largoCm * anchoCm * altoCm) / FactorDivisorVolumetrico, 3);
            PesoFacturableKg = Math.Max(PesoKg, PesoVolumetricoKg);
            BaseCobro = PesoVolumetricoKg > PesoKg ? "Volumetrico" : "Peso Real";
            CostoEnvioMxn = CalcularCosto(PesoFacturableKg, urgencia);
            CodigoPostalDestino = codigoPostalDestino;
            Urgencia = urgencia;
            IdNodoDestino = string.IsNullOrWhiteSpace(idNodoDestino) ? "DOM-01" : idNodoDestino.Trim().ToUpperInvariant();
        }

        private static void ValidarDatosBase(string numeroGuia, double pesoKg, int codigoPostalDestino)
        {
            if (string.IsNullOrWhiteSpace(numeroGuia))
            {
                throw new ArgumentException("El numero de guia es obligatorio.", nameof(numeroGuia));
            }
            if (pesoKg <= 0 || double.IsNaN(pesoKg) || double.IsInfinity(pesoKg))
            {
                throw new ArgumentOutOfRangeException(nameof(pesoKg), "El peso debe ser mayor que cero.");
            }
            if (pesoKg > PesoMaximoPaqueteKg)
            {
                throw new ArgumentOutOfRangeException(nameof(pesoKg), $"El peso excede el limite maximo permitido por paquete ({PesoMaximoPaqueteKg:F0} kg).");
            }
            if (codigoPostalDestino < 1000 || codigoPostalDestino > 99999)
            {
                throw new ArgumentOutOfRangeException(nameof(codigoPostalDestino), "El codigo postal destino es invalido.");
            }
        }

        private static void ValidarDimension(double valorCm, string nombreParametro)
        {
            if (valorCm <= 0 || double.IsNaN(valorCm) || double.IsInfinity(valorCm))
            {
                throw new ArgumentOutOfRangeException(nombreParametro, "Las dimensiones de la caja deben ser mayores que cero.");
            }
            if (valorCm > DimensionMaximaCm)
            {
                throw new ArgumentOutOfRangeException(nombreParametro, $"Cada lado de la caja no puede superar {DimensionMaximaCm:F0} cm.");
            }
        }

        private static double CalcularCosto(double pesoFacturableKg, NivelUrgencia urgencia)
        {
            double multiplicador = urgencia switch
            {
                NivelUrgencia.Express => 1.50,
                NivelUrgencia.Prioritario => 1.25,
                _ => 1.00
            };
            return Math.Round(pesoFacturableKg * TarifaBaseMxnPorKg * multiplicador, 2);
        }

        public override string ToString()
        {
            return $"{NumeroGuia} | {PesoKg:F1} kg (Vol: {PesoVolumetricoKg:F1} kg) | {LargoCm:F0}x{AnchoCm:F0}x{AltoCm:F0} cm | ${CostoEnvioMxn:F2}";
        }
    }
}
