using System.Globalization;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Servicios;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Visualizacion
{
    public partial class FormPlanViajes : Form
    {
        private readonly PaqueteEnvio[] _paquetesCola;
        private readonly BancoPruebasRendimiento _bancoPruebas;
        private readonly PlanificadorViajesDespacho _planificador;
        private readonly string _rutaOptima;

        public FormPlanViajes(
            PaqueteEnvio[] paquetesCola,
            BancoPruebasRendimiento bancoPruebas,
            string rutaOptima)
        {
            InitializeComponent();
            _paquetesCola = paquetesCola ?? Array.Empty<PaqueteEnvio>();
            _bancoPruebas = bancoPruebas ?? throw new ArgumentNullException(nameof(bancoPruebas));
            _planificador = new PlanificadorViajesDespacho();
            _rutaOptima = string.IsNullOrWhiteSpace(rutaOptima) ? "ALM-01 -> ACO-03 -> DOM-02 (560.0 km)" : rutaOptima;
        }

        private void FormPlanViajes_Load(object? sender, EventArgs e)
        {
            cmbTipoCamion.Items.Clear();
            cmbTipoCamion.Items.Add(EspecificacionCamion.Obtener(TipoCamionEstandar.Camion3Toneladas));
            cmbTipoCamion.Items.Add(EspecificacionCamion.Obtener(TipoCamionEstandar.Camion5Toneladas));
            cmbTipoCamion.Items.Add(EspecificacionCamion.Obtener(TipoCamionEstandar.Trailer20Toneladas));
            cmbTipoCamion.SelectedIndex = 0;

            cmbOrigenLote.SelectedIndex = _paquetesCola.Length > 0 ? 0 : 1;
            EjecutarPlanificacion();
        }

        private void btnCalcularViajes_Click(object? sender, EventArgs e)
        {
            EjecutarPlanificacion();
        }

        private void EjecutarPlanificacion()
        {
            EspecificacionCamion spec = cmbTipoCamion.SelectedItem is EspecificacionCamion s
                ? s
                : EspecificacionCamion.Obtener(TipoCamionEstandar.Camion3Toneladas);

            double factorVol = (double)numAprovechamiento.Value / 100.0;

            PaqueteEnvio[] lote = cmbOrigenLote.SelectedIndex switch
            {
                0 => _paquetesCola,
                1 => _bancoPruebas.GenerarLoteAleatorio(500, 2026),
                _ => _bancoPruebas.GenerarLoteAleatorio(5000, 2026)
            };

            PlanViajesResultado plan = _planificador.PlanificarLoteHomogeneo(lote, spec.Tipo, _rutaOptima, factorVol);

            dgvViajes.Rows.Clear();
            for (int i = 0; i < plan.Viajes.Length; i++)
            {
                ViajeDespacho v = plan.Viajes[i];
                dgvViajes.Rows.Add(
                    $"#{v.NumeroViaje}",
                    v.CantidadPaquetes.ToString("N0"),
                    v.PesoRealTotalKg.ToString("F1", CultureInfo.InvariantCulture),
                    v.PesoVolumetricoTotalKg.ToString("F1", CultureInfo.InvariantCulture),
                    v.PesoFacturableTotalKg.ToString("F1", CultureInfo.InvariantCulture),
                    v.VolumenTotalM3.ToString("F2", CultureInfo.InvariantCulture),
                    $"{v.PorcentajeUsoPeso:F1}%",
                    $"{v.PorcentajeUsoVolumenUtil:F1}%",
                    v.FactorLimitante,
                    $"${v.CostoTotalMxn:N2}",
                    v.ResumenGuias);
            }

            lblResumenPlan.Text =
                $"Ruta: {plan.RutaOptima} | Camion: {plan.CamionBase.Descripcion} (Max {plan.CamionBase.CapacidadPesoKg:N0} kg / {plan.CapacidadVolumenUtilM3:F2} m3 util al {plan.FactorAprovechamientoVolumen * 100:F0}%)\r\n" +
                $"Viajes necesarios: {plan.Viajes.Length:N0} | Cajas planificadas: {plan.TotalPaquetesPlanificados:N0} (Excedentes: {plan.TotalPaquetesExcedentes}) | " +
                $"Peso Real: {plan.PesoRealAcumuladoKg:N1} kg | P. Vol: {plan.PesoVolumetricoAcumuladoKg:N1} kg | Facturable: {plan.PesoFacturableAcumuladoKg:N1} kg | Total: ${plan.CostoTotalEnviosMxn:N2} MXN";
        }
    }
}
