namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class ResultadoAsignacion
    {
        public string NumeroGuia { get; }
        public NivelUrgencia Urgencia { get; }
        public double PesoKg { get; }
        public double VolumenM3 { get; }
        public double PesoVolumetricoKg { get; }
        public double PesoFacturableKg { get; }
        public string BaseCobro { get; }
        public double CostoEnvioMxn { get; }
        public bool Asignado { get; }
        public string IdVehiculoAsignado { get; }
        public string Observacion { get; }

        public ResultadoAsignacion(
            string numeroGuia,
            NivelUrgencia urgencia,
            double pesoKg,
            double volumenM3,
            bool asignado,
            string idVehiculoAsignado,
            string observacion,
            double pesoVolumetricoKg = 0,
            double pesoFacturableKg = 0,
            string baseCobro = "Peso Real",
            double costoEnvioMxn = 0)
        {
            NumeroGuia = numeroGuia;
            Urgencia = urgencia;
            PesoKg = pesoKg;
            VolumenM3 = volumenM3;
            PesoVolumetricoKg = pesoVolumetricoKg;
            PesoFacturableKg = pesoFacturableKg > 0 ? pesoFacturableKg : Math.Max(pesoKg, pesoVolumetricoKg);
            BaseCobro = string.IsNullOrWhiteSpace(baseCobro) ? "Peso Real" : baseCobro;
            CostoEnvioMxn = costoEnvioMxn;
            Asignado = asignado;
            IdVehiculoAsignado = idVehiculoAsignado;
            Observacion = observacion;
        }
    }
}
