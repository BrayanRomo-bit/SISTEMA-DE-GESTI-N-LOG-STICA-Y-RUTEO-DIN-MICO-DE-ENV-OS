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
            return tipo switch
            {
                TipoCamionEstandar.Camion3Toneladas => new EspecificacionCamion(tipo, "Camion 3 Toneladas", 3000.0, 18.0),
                TipoCamionEstandar.Camion5Toneladas => new EspecificacionCamion(tipo, "Camion 5 Toneladas", 5000.0, 30.0),
                _ => new EspecificacionCamion(TipoCamionEstandar.Trailer20Toneladas, "Trailer 20 Toneladas", 20000.0, 75.0)
            };
        }

        public override string ToString()
        {
            return $"{Descripcion} ({CapacidadPesoKg:N0} kg / {CapacidadVolumenM3:F1} m3)";
        }
    }
}
