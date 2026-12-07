namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class ResultadoAsignacion
    {
        public string NumeroGuia { get; }
        public NivelUrgencia Urgencia { get; }
        public double PesoKg { get; }
        public double VolumenM3 { get; }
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
            string observacion)
        {
            NumeroGuia = numeroGuia;
            Urgencia = urgencia;
            PesoKg = pesoKg;
            VolumenM3 = volumenM3;
            Asignado = asignado;
            IdVehiculoAsignado = idVehiculoAsignado;
            Observacion = observacion;
        }
    }
}
