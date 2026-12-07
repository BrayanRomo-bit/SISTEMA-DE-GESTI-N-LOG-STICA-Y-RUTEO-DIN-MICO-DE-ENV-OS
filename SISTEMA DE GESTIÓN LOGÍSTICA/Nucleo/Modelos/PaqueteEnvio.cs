namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class PaqueteEnvio
    {
        public string NumeroGuia { get; }
        public double PesoKg { get; }
        public double VolumenM3 { get; }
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
            if (string.IsNullOrWhiteSpace(numeroGuia))
            {
                throw new ArgumentException("El numero de guia es obligatorio.", nameof(numeroGuia));
            }
            if (pesoKg <= 0 || double.IsNaN(pesoKg) || double.IsInfinity(pesoKg))
            {
                throw new ArgumentOutOfRangeException(nameof(pesoKg), "El peso debe ser mayor que cero.");
            }
            if (volumenM3 <= 0 || double.IsNaN(volumenM3) || double.IsInfinity(volumenM3))
            {
                throw new ArgumentOutOfRangeException(nameof(volumenM3), "El volumen debe ser mayor que cero.");
            }
            if (codigoPostalDestino < 1000 || codigoPostalDestino > 99999)
            {
                throw new ArgumentOutOfRangeException(nameof(codigoPostalDestino), "El codigo postal destino es invalido.");
            }

            NumeroGuia = numeroGuia.Trim().ToUpperInvariant();
            PesoKg = pesoKg;
            VolumenM3 = volumenM3;
            CodigoPostalDestino = codigoPostalDestino;
            Urgencia = urgencia;
            IdNodoDestino = string.IsNullOrWhiteSpace(idNodoDestino) ? "DOM-01" : idNodoDestino.Trim().ToUpperInvariant();
        }

        public override string ToString()
        {
            return $"{NumeroGuia} | {PesoKg:F2} kg | CP {CodigoPostalDestino} | {Urgencia}";
        }
    }
}
