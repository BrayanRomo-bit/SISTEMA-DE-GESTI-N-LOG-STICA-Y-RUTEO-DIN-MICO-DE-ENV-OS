namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class ViajeDespacho
    {
        public int NumeroViaje { get; }
        public string RutaAsignada { get; }
        public int CantidadPaquetes { get; }
        public double PesoRealTotalKg { get; }
        public double PesoVolumetricoTotalKg { get; }
        public double PesoFacturableTotalKg { get; }
        public double VolumenTotalM3 { get; }
        public double PorcentajeUsoPeso { get; }
        public double PorcentajeUsoVolumenUtil { get; }
        public string FactorLimitante { get; }
        public double CostoTotalMxn { get; }
        public string ResumenGuias { get; }

        public ViajeDespacho(
            int numeroViaje,
            string rutaAsignada,
            int cantidadPaquetes,
            double pesoRealTotalKg,
            double pesoVolumetricoTotalKg,
            double pesoFacturableTotalKg,
            double volumenTotalM3,
            double porcentajeUsoPeso,
            double porcentajeUsoVolumenUtil,
            string factorLimitante,
            double costoTotalMxn,
            string resumenGuias)
        {
            NumeroViaje = numeroViaje;
            RutaAsignada = rutaAsignada;
            CantidadPaquetes = cantidadPaquetes;
            PesoRealTotalKg = pesoRealTotalKg;
            PesoVolumetricoTotalKg = pesoVolumetricoTotalKg;
            PesoFacturableTotalKg = pesoFacturableTotalKg;
            VolumenTotalM3 = volumenTotalM3;
            PorcentajeUsoPeso = porcentajeUsoPeso;
            PorcentajeUsoVolumenUtil = porcentajeUsoVolumenUtil;
            FactorLimitante = factorLimitante;
            CostoTotalMxn = costoTotalMxn;
            ResumenGuias = resumenGuias;
        }
    }

    public sealed class PlanViajesResultado
    {
        public EspecificacionCamion CamionBase { get; }
        public double FactorAprovechamientoVolumen { get; }
        public double CapacidadVolumenUtilM3 { get; }
        public string RutaOptima { get; }
        public ViajeDespacho[] Viajes { get; }
        public int TotalPaquetesEvaluados { get; }
        public int TotalPaquetesPlanificados { get; }
        public int TotalPaquetesExcedentes { get; }
        public double PesoRealAcumuladoKg { get; }
        public double PesoVolumetricoAcumuladoKg { get; }
        public double PesoFacturableAcumuladoKg { get; }
        public double VolumenAcumuladoM3 { get; }
        public double CostoTotalEnviosMxn { get; }

        public PlanViajesResultado(
            EspecificacionCamion camionBase,
            double factorAprovechamientoVolumen,
            double capacidadVolumenUtilM3,
            string rutaOptima,
            ViajeDespacho[] viajes,
            int totalPaquetesEvaluados,
            int totalPaquetesPlanificados,
            int totalPaquetesExcedentes,
            double pesoRealAcumuladoKg,
            double pesoVolumetricoAcumuladoKg,
            double pesoFacturableAcumuladoKg,
            double volumenAcumuladoM3,
            double costoTotalEnviosMxn)
        {
            CamionBase = camionBase;
            FactorAprovechamientoVolumen = factorAprovechamientoVolumen;
            CapacidadVolumenUtilM3 = capacidadVolumenUtilM3;
            RutaOptima = rutaOptima;
            Viajes = viajes;
            TotalPaquetesEvaluados = totalPaquetesEvaluados;
            TotalPaquetesPlanificados = totalPaquetesPlanificados;
            TotalPaquetesExcedentes = totalPaquetesExcedentes;
            PesoRealAcumuladoKg = pesoRealAcumuladoKg;
            PesoVolumetricoAcumuladoKg = pesoVolumetricoAcumuladoKg;
            PesoFacturableAcumuladoKg = pesoFacturableAcumuladoKg;
            VolumenAcumuladoM3 = volumenAcumuladoM3;
            CostoTotalEnviosMxn = costoTotalEnviosMxn;
        }
    }
}
