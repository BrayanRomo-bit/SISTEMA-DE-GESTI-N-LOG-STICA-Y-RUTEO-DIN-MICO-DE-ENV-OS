namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public enum TipoCamionEstandar
    {
        Camion3Toneladas = 1,
        Camion5Toneladas = 2,
        Trailer20Toneladas = 3
    }

    public readonly struct EspecificacionCamion
    {
        public TipoCamionEstandar Tipo { get; }
        public string Descripcion { get; }
        public double CapacidadPesoKg { get; }
        public double CapacidadVolumenM3 { get; }

        public EspecificacionCamion(
            TipoCamionEstandar tipo,
            string descripcion,
            double capacidadPesoKg,
            double capacidadVolumenM3)
        {
            Tipo = tipo;
            Descripcion = descripcion;
            CapacidadPesoKg = capacidadPesoKg;
            CapacidadVolumenM3 = capacidadVolumenM3;
        }

        public static EspecificacionCamion Obtener(TipoCamionEstandar tipo)
        {
            ConfiguracionCamionJson[] catalogo = ConfiguracionLogistica.Actual.CamionesEstandar;
            string nombreTipo = tipo.ToString();

            for (int i = 0; i < catalogo.Length; i++)
            {
                ConfiguracionCamionJson item = catalogo[i];
                if (string.Equals(item.Tipo, nombreTipo, StringComparison.OrdinalIgnoreCase))
                {
                    return new EspecificacionCamion(tipo, item.Descripcion, item.CapacidadPesoKg, item.CapacidadVolumenM3);
                }
            }

            if (catalogo.Length > 0)
            {
                ConfiguracionCamionJson respaldo = catalogo[0];
                return new EspecificacionCamion(tipo, respaldo.Descripcion, respaldo.CapacidadPesoKg, respaldo.CapacidadVolumenM3);
            }

            throw new InvalidOperationException($"No existe configuracion para el tipo de camion '{tipo}'.");
        }

        public override string ToString()
        {
            return $"{Descripcion} ({CapacidadPesoKg:N0} kg / {CapacidadVolumenM3:F1} m3)";
        }
    }
}
