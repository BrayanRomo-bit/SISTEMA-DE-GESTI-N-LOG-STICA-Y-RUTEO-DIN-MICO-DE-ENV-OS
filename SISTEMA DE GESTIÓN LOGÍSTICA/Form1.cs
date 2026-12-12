using System.Globalization;
using System.Text;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Algoritmos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Servicios;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Visualizacion;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA
{
    public partial class Form1 : Form
    {
        private readonly IGrafoPonderado _grafoLogistico;
        private readonly IAlgoritmoRuteo _motorDijkstra;
        private readonly GestorFlotaVehicular _gestorFlota;
        private readonly AsignadorCargaVehicular _asignadorCarga;
        private readonly ColaPrioridadDespacho _colaEntrada;
        private readonly TablaHashPaquetes _indiceGuias;
        private readonly PilaAuditoria _pilaAuditoria;
        private readonly IReconstructorRuta _reconstructorRuta;
        private readonly OrdenadorQuickSort _ordenadorQuickSort;
        private readonly BuscadorSecuencialYBinario _buscador;
        private readonly BancoPruebasRendimiento _bancoPruebas;
        private readonly ProveedorEscenarioLogistico _proveedorEscenario;
        private readonly PlanificadorViajesDespacho _planificadorViajes;
        private readonly ServicioPersistenciaJson _servicioJson;
        private readonly RenderizadorGrafo _renderizadorGrafo;
        private readonly RenderizadorGraficaBenchmark _renderizadorBenchmark;

        private ResultadoDijkstra? _ultimoResultadoDijkstra;
        private ResultadoBenchmarkOrdenamiento[] _ultimosResultadosOrdenamiento;
        private ResultadoBenchmarkBusqueda[] _ultimosResultadosBusqueda;
        private string? _idNodoSeleccionadoGrafo;
        private string? _idNodoDestinoEdicionGrafo;
        private readonly System.Windows.Forms.Timer _timerAutoPaso;
        private bool _actualizandoGridsFlota;

        public Form1()
        {
            InitializeComponent();

            _grafoLogistico = new GrafoPonderadoLogistico();
            _motorDijkstra = new MotorDijkstra();
            _gestorFlota = new GestorFlotaVehicular();
            _asignadorCarga = new AsignadorCargaVehicular(_gestorFlota);
            _colaEntrada = new ColaPrioridadDespacho();
            _indiceGuias = new TablaHashPaquetes();
            _pilaAuditoria = new PilaAuditoria();
            _reconstructorRuta = new ReconstructorRutaRecursiva();
            _ordenadorQuickSort = new OrdenadorQuickSort();
            _buscador = new BuscadorSecuencialYBinario();
            _bancoPruebas = new BancoPruebasRendimiento(_ordenadorQuickSort, _buscador);
            _proveedorEscenario = new ProveedorEscenarioLogistico();
            _planificadorViajes = new PlanificadorViajesDespacho();
            _servicioJson = new ServicioPersistenciaJson();
            _renderizadorGrafo = new RenderizadorGrafo();
            _renderizadorBenchmark = new RenderizadorGraficaBenchmark();

            _ultimosResultadosOrdenamiento = Array.Empty<ResultadoBenchmarkOrdenamiento>();
            _ultimosResultadosBusqueda = Array.Empty<ResultadoBenchmarkBusqueda>();
            _timerAutoPaso = new System.Windows.Forms.Timer { Interval = 1000 };
            _timerAutoPaso.Tick += TimerAutoPaso_Tick;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            CargarCatalogosCombos();
            RestaurarEscenarioCompleto();
            ActualizarVistaPreviaVolumetrica();
        }

        private void CargarCatalogosCombos()
        {
            cmbNodoTipo.DataSource = Enum.GetValues(typeof(TipoNodoLogistico));
            cmbEditNodoTipo.DataSource = Enum.GetValues(typeof(TipoNodoLogistico));
            cmbPaqUrgencia.DataSource = Enum.GetValues(typeof(NivelUrgencia));
            cmbCriterioOrden.DataSource = Enum.GetValues(typeof(CriterioOrdenamiento));
            cmbMetodoBusqueda.Items.Clear();
            cmbMetodoBusqueda.Items.AddRange(new object[]
            {
                "Todos (Binaria + ABB + Hash)",
                "Tabla Hash O(1)",
                "Busqueda Binaria O(log n)",
                "Arbol Binario (ABB) O(log n)"
            });
            cmbMetodoBusqueda.SelectedIndex = 0;
            cmbPrioridadReparto.DataSource = Enum.GetValues(typeof(PrioridadReparto));
        }

        private void RestaurarEscenarioCompleto()
        {
            _proveedorEscenario.CargarRedInicial(_grafoLogistico);
            _proveedorEscenario.CargarFlotaInicial(_gestorFlota);
            _proveedorEscenario.CargarLoteDespachoEjemplo(_colaEntrada, _indiceGuias);
            _pilaAuditoria.Limpiar();
            _ultimoResultadoDijkstra = null;

            RefrescarVistasRedYFlota();
            RefrescarVistaColaPendiente();
            dgvResultadosAsignacion.Rows.Clear();
            dgvBitacoraTransporte.Rows.Clear();
            dgvTrazaDijkstra.Rows.Clear();
            RefrescarHistorialAuditoriaInline();

            if (cmbRutaOrigen.Items.Count > 0 && cmbRutaDestino.Items.Count > 5)
            {
                cmbRutaOrigen.SelectedIndex = 0;
                cmbRutaDestino.SelectedIndex = 5;
                EjecutarCalculoDijkstra();
            }

            ActualizarBarraEstado("Escenario logistico base cargado correctamente.");
        }

        private void RefrescarVistasRedYFlota()
        {
            NodoDistribucion[] nodos = _grafoLogistico.ObtenerTodosLosNodos();
            AristaVial[] aristas = _grafoLogistico.ObtenerTodasLasAristas();
            VehiculoFlota[] flota = _gestorFlota.ObtenerFlota();

            dgvNodos.Rows.Clear();
            for (int i = 0; i < nodos.Length; i++)
            {
                NodoDistribucion n = nodos[i];
                dgvNodos.Rows.Add(n.Id, n.Nombre, n.Tipo.ToString(), n.CodigoPostal);
            }

            dgvAristas.Rows.Clear();
            for (int i = 0; i < aristas.Length; i++)
            {
                AristaVial a = aristas[i];
                dgvAristas.Rows.Add(
                    a.IdOrigen,
                    a.IdDestino,
                    a.DistanciaKm.ToString("F1", CultureInfo.InvariantCulture),
                    a.TiempoEstimadoMin.ToString("F1", CultureInfo.InvariantCulture));
            }

            string? idSelCarga = dgvEstadoCargaFlota.SelectedRows.Count > 0
                ? dgvEstadoCargaFlota.SelectedRows[0].Cells[0].Value?.ToString()
                : null;
            string? idSelTrans = dgvFlotaTransportes.SelectedRows.Count > 0
                ? dgvFlotaTransportes.SelectedRows[0].Cells[0].Value?.ToString()
                : null;

            _actualizandoGridsFlota = true;
            try
            {
                dgvFlota.Rows.Clear();
                dgvEstadoCargaFlota.Rows.Clear();
                dgvFlotaTransportes.Rows.Clear();
                for (int i = 0; i < flota.Length; i++)
                {
                    VehiculoFlota v = flota[i];
                    dgvFlota.Rows.Add(
                        v.IdVehiculo,
                        v.Modelo,
                        v.Placa,
                        v.CapacidadPesoKg.ToString("F1", CultureInfo.InvariantCulture),
                        v.PesoActualKg.ToString("F1", CultureInfo.InvariantCulture),
                        $"{v.PorcentajeUsoPeso:F1}%",
                        v.CantidadPaquetes);

                    dgvEstadoCargaFlota.Rows.Add(
                        v.IdVehiculo,
                        v.Modelo,
                        v.Estado.ToString(),
                        v.IdNodoActual,
                        $"{v.PesoActualKg:F1} / {v.CapacidadPesoKg:F1}",
                        $"{v.PorcentajeUsoPeso:F1}%",
                        $"{v.VolumenActualM3:F2} / {v.CapacidadVolumenUtilM3:F2}",
                        v.CantidadPaquetes);

                    dgvFlotaTransportes.Rows.Add(
                        v.IdVehiculo,
                        v.Estado.ToString(),
                        v.IdNodoActual,
                        $"{v.PesoActualKg:F0} kg ({v.CantidadPaquetes} cajas)",
                        v.ObtenerRutaFormateada(),
                        v.ObtenerRastroFormateado());
                }

                RestaurarSeleccionVehiculo(dgvEstadoCargaFlota, idSelCarga);
                RestaurarSeleccionVehiculo(dgvFlotaTransportes, idSelTrans ?? idSelCarga);
            }
            finally
            {
                _actualizandoGridsFlota = false;
            }

            string[] idsNodos = new string[nodos.Length];
            List<string> idsOrigenValidos = new List<string>();
            for (int i = 0; i < nodos.Length; i++)
            {
                idsNodos[i] = nodos[i].Id;
                if (nodos[i].Tipo != TipoNodoLogistico.DomicilioEntrega)
                {
                    idsOrigenValidos.Add(nodos[i].Id);
                }
            }

            ActualizarComboConservandoSeleccion(cmbVehOrigen, idsOrigenValidos.ToArray());
            ActualizarComboConservandoSeleccion(cmbAristaOrigen, idsNodos);
            ActualizarComboConservandoSeleccion(cmbAristaDestino, idsNodos);
            ActualizarComboConservandoSeleccion(cmbRutaOrigen, idsNodos);
            ActualizarComboConservandoSeleccion(cmbRutaDestino, idsNodos);
            ActualizarComboConservandoSeleccion(cmbPaqOrigen, idsOrigenValidos.ToArray());
            ActualizarComboConservandoSeleccion(cmbPaqDestino, idsNodos);
            ActualizarPanelEdicionGrafo();
            RefrescarHistorialAuditoriaInline();

            pbMapaGrafo.Invalidate();
            pbMapaTransportes.Invalidate();
        }

        private static void RestaurarSeleccionVehiculo(DataGridView grid, string? idVehiculo)
        {
            if (grid.Rows.Count == 0)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(idVehiculo))
            {
                for (int i = 0; i < grid.Rows.Count; i++)
                {
                    if (string.Equals(grid.Rows[i].Cells[0].Value?.ToString(), idVehiculo, StringComparison.OrdinalIgnoreCase))
                    {
                        grid.ClearSelection();
                        grid.Rows[i].Selected = true;
                        return;
                    }
                }
            }

            grid.ClearSelection();
            grid.Rows[0].Selected = true;
        }

        private void RefrescarHistorialAuditoriaInline()
        {
            RegistroAuditoria[] historial = _pilaAuditoria.ObtenerHistorial();
            string? filtroVehiculo = null;
            if (chkFiltrarHistVehiculo.Checked && dgvFlotaTransportes.SelectedRows.Count > 0)
            {
                filtroVehiculo = dgvFlotaTransportes.SelectedRows[0].Cells[0].Value?.ToString();
            }

            dgvHistorialTransporte.Rows.Clear();
            int mostrados = 0;
            for (int i = 0; i < historial.Length; i++)
            {
                RegistroAuditoria r = historial[i];
                if (!string.IsNullOrWhiteSpace(filtroVehiculo))
                {
                    bool coincideRef = string.Equals(r.NumeroGuia, filtroVehiculo, StringComparison.OrdinalIgnoreCase);
                    bool coincideDesc = r.Descripcion.Contains(filtroVehiculo, StringComparison.OrdinalIgnoreCase);
                    if (!coincideRef && !coincideDesc)
                    {
                        continue;
                    }
                }

                dgvHistorialTransporte.Rows.Add(
                    r.InstanteUtc.ToLocalTime().ToString("HH:mm:ss"),
                    r.NumeroGuia,
                    $"{r.EstadoAnterior} -> {r.EstadoNuevo}",
                    r.Descripcion);
                mostrados++;
            }

            lblConteoHistorial.Text = !string.IsNullOrWhiteSpace(filtroVehiculo)
                ? $"Registros ({filtroVehiculo}): {mostrados}/{historial.Length}"
                : $"Registros: {mostrados}";
        }

        private static void ActualizarComboConservandoSeleccion(ComboBox combo, string[] valores)
        {
            string? seleccionPrevia = combo.SelectedItem?.ToString();
            combo.BeginUpdate();
            combo.Items.Clear();
            for (int i = 0; i < valores.Length; i++)
            {
                combo.Items.Add(valores[i]);
            }

            if (seleccionPrevia != null && combo.Items.Contains(seleccionPrevia))
            {
                combo.SelectedItem = seleccionPrevia;
            }
            else if (combo.Items.Count > 0)
            {
                combo.SelectedIndex = 0;
            }
            combo.EndUpdate();
        }

        private void RefrescarVistaColaPendiente()
        {
            grpAgregarPaqueteCola.Text = $"Registro de Paquete (pendientes: {_colaEntrada.Cantidad})";

            dgvColaPendiente.Rows.Clear();
            PaqueteEnvio[] pendientes = _colaEntrada.ObtenerElementosPendientes();
            for (int i = 0; i < pendientes.Length; i++)
            {
                PaqueteEnvio p = pendientes[i];
                dgvColaPendiente.Rows.Add(
                    p.NumeroGuia,
                    p.Urgencia.ToString(),
                    $"{p.PesoKg:F0} kg\r\n{p.VolumenM3:F2} m3",
                    $"{p.IdNodoOrigen} ->\r\n{p.IdNodoDestino}");
            }
        }

        private void ActualizarBarraEstado(string mensaje)
        {
            lblEstadoGeneral.Text = $"{mensaje} | Nodos: {_grafoLogistico.CantidadNodos} | Aristas: {_grafoLogistico.CantidadAristas} | Vehiculos: {_gestorFlota.CantidadVehiculos}";
        }

        private void btnAgregarNodo_Click(object? sender, EventArgs e)
        {
            try
            {
                TipoNodoLogistico tipo = (TipoNodoLogistico)(cmbNodoTipo.SelectedItem ?? TipoNodoLogistico.DomicilioEntrega);
                NodoDistribucion nuevo = new NodoDistribucion(
                    txtNodoId.Text,
                    txtNodoNombre.Text,
                    tipo,
                    (int)numNodoCp.Value,
                    (float)numNodoX.Value / 100f,
                    (float)numNodoY.Value / 100f);

                _grafoLogistico.AgregarNodo(nuevo);
                txtNodoId.Clear();
                txtNodoNombre.Clear();
                RefrescarVistasRedYFlota();
                ActualizarBarraEstado($"Nodo '{nuevo.Id}' agregado al grafo.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validacion de Nodo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminarNodo_Click(object? sender, EventArgs e)
        {
            if (dgvNodos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un nodo de la tabla para eliminar.", "Eliminar Nodo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgvNodos.SelectedRows[0].Cells[0].Value?.ToString() ?? string.Empty;
            if (_grafoLogistico.EliminarNodo(id))
            {
                _ultimoResultadoDijkstra = null;
                dgvTrazaDijkstra.Rows.Clear();
                RefrescarVistasRedYFlota();
                ActualizarBarraEstado($"Nodo '{id}' y sus aristas incidentes eliminados.");
            }
        }

        private void btnAgregarArista_Click(object? sender, EventArgs e)
        {
            try
            {
                string origen = cmbAristaOrigen.SelectedItem?.ToString() ?? string.Empty;
                string destino = cmbAristaDestino.SelectedItem?.ToString() ?? string.Empty;
                double distancia = (double)numAristaDistancia.Value;
                double tiempo = (double)numAristaTiempo.Value;

                AristaVial arista = new AristaVial(origen, destino, distancia, tiempo, Math.Round(distancia * ConfiguracionLogistica.Actual.TarifaPeajePorKm, 2));
                _grafoLogistico.AgregarArista(arista, chkAristaBidireccional.Checked);
                RefrescarVistasRedYFlota();
                ActualizarBarraEstado($"Conexion vial {arista.IdOrigen} -> {arista.IdDestino} registrada.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validacion de Arista", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminarArista_Click(object? sender, EventArgs e)
        {
            if (dgvAristas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una arista de la tabla para eliminar.", "Eliminar Arista", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string origen = dgvAristas.SelectedRows[0].Cells[0].Value?.ToString() ?? string.Empty;
            string destino = dgvAristas.SelectedRows[0].Cells[1].Value?.ToString() ?? string.Empty;

            if (_grafoLogistico.EliminarArista(origen, destino, chkAristaBidireccional.Checked))
            {
                _ultimoResultadoDijkstra = null;
                RefrescarVistasRedYFlota();
                ActualizarBarraEstado($"Conexion {origen} -> {destino} eliminada.");
            }
        }

        private void btnAgregarVehiculo_Click(object? sender, EventArgs e)
        {
            try
            {
                string? nodoBase = cmbVehOrigen.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(nodoBase))
                {
                    MessageBox.Show("Debe existir al menos un Almacen Central o Centro de Acopio para asignar como origen del vehiculo.", "Validacion de Vehiculo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                NodoDistribucion? nodoOrigen = _grafoLogistico.BuscarNodo(nodoBase);
                if (nodoOrigen == null || nodoOrigen.Tipo == TipoNodoLogistico.DomicilioEntrega)
                {
                    MessageBox.Show("El origen de un vehiculo solo puede ser un Almacen Central o Centro de Acopio (no un domicilio).", "Validacion de Vehiculo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                VehiculoFlota vehiculo = new VehiculoFlota(
                    txtVehId.Text,
                    txtVehModelo.Text,
                    txtVehPlaca.Text,
                    (double)numVehPeso.Value,
                    (double)numVehVolumen.Value,
                    nodoBase);

                _gestorFlota.RegistrarVehiculo(vehiculo);
                txtVehId.Clear();
                txtVehModelo.Clear();
                txtVehPlaca.Clear();
                RefrescarVistasRedYFlota();
                ActualizarBarraEstado($"Vehiculo '{vehiculo.IdVehiculo}' registrado en flota dinamica.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validacion de Vehiculo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRestaurarEscenario_Click(object? sender, EventArgs e)
        {
            RestaurarEscenarioCompleto();
        }

        private void btnCalcularRuta_Click(object? sender, EventArgs e)
        {
            EjecutarCalculoDijkstra();
        }

        private void btnLimpiarRuta_Click(object? sender, EventArgs e)
        {
            _ultimoResultadoDijkstra = null;
            dgvTrazaDijkstra.Rows.Clear();
            lblResumenRuta.ForeColor = Color.FromArgb(31, 45, 61);
            lblResumenRuta.BackColor = Color.Transparent;
            lblResumenRuta.Text = "Seleccione origen y destino y presione Calcular Ruta Optima.";
            pbMapaGrafo.Invalidate();
            pbMapaTransportes.Invalidate();
            ActualizarBarraEstado("Calculo de Dijkstra limpiado.");
        }

        private void btnEditarMatriz_Click(object? sender, EventArgs e)
        {
            using FormMatrizAdyacencia ventana = new FormMatrizAdyacencia(_grafoLogistico);
            if (ventana.ShowDialog(this) == DialogResult.OK)
            {
                RefrescarVistasRedYFlota();
                EjecutarCalculoDijkstra();
                ActualizarBarraEstado("Matriz de adyacencia actualizada y ruta recalculada.");
            }
        }

        private void EjecutarCalculoDijkstra()
        {
            try
            {
                string origen = cmbRutaOrigen.SelectedItem?.ToString() ?? string.Empty;
                string destino = cmbRutaDestino.SelectedItem?.ToString() ?? string.Empty;

                _ultimoResultadoDijkstra = _motorDijkstra.CalcularRutaOptima(_grafoLogistico, origen, destino, _reconstructorRuta);

                dgvTrazaDijkstra.Rows.Clear();
                for (int i = 0; i < _ultimoResultadoDijkstra.TrazaEjecucion.Length; i++)
                {
                    PasoTrazaDijkstra paso = _ultimoResultadoDijkstra.TrazaEjecucion[i];
                    dgvTrazaDijkstra.Rows.Add(
                        paso.Iteracion,
                        paso.IdNodoSeleccionado,
                        paso.DistanciaAcumuladaKm.ToString("F1", CultureInfo.InvariantCulture),
                        paso.RelajacionesAplicadas,
                        paso.ResumenDistancias);
                }

                if (_ultimoResultadoDijkstra.EsAlcanzable)
                {
                    lblResumenRuta.ForeColor = Color.FromArgb(31, 45, 61);
                    lblResumenRuta.BackColor = Color.Transparent;
                    lblResumenRuta.Text = $"Ruta optima: {_ultimoResultadoDijkstra.ObtenerRutaFormateada()} | Distancia: {_ultimoResultadoDijkstra.DistanciaTotalKm:F1} km | Tiempo: {_ultimoResultadoDijkstra.TiempoTotalEstimadoMin:F1} min | Calculo: {_ultimoResultadoDijkstra.TiempoCalculoMicrosegundos} us";
                }
                else
                {
                    lblResumenRuta.ForeColor = Color.FromArgb(180, 35, 24);
                    lblResumenRuta.BackColor = Color.FromArgb(254, 242, 242);
                    lblResumenRuta.Text = $"ALERTA [GRAFO NO CONEXO]: No existe ruta disponible entre '{origen}' y '{destino}' (destino inalcanzable, distancia = ∞).";

                    int filaAlerta = dgvTrazaDijkstra.Rows.Add(
                        "FIN",
                        destino,
                        "∞",
                        "GRAFO NO CONEXO: Destino inalcanzable",
                        $"No existe camino desde {origen} hasta {destino}.");
                    dgvTrazaDijkstra.Rows[filaAlerta].DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    dgvTrazaDijkstra.Rows[filaAlerta].DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    dgvTrazaDijkstra.Rows[filaAlerta].DefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                }

                pbMapaGrafo.Invalidate();
                pbMapaTransportes.Invalidate();
                ActualizarBarraEstado(_ultimoResultadoDijkstra.EsAlcanzable
                    ? $"Dijkstra ejecutado de {origen} a {destino}."
                    : $"GRAFO NO CONEXO: No existe ruta de {origen} a {destino}.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Calculo de Ruta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnProbarNodoAislado_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_grafoLogistico.BuscarNodo("DOM-ISL") == null)
                {
                    _grafoLogistico.AgregarNodo(new NodoDistribucion(
                        "DOM-ISL",
                        "Zona Aislada La Paz",
                        TipoNodoLogistico.DomicilioEntrega,
                        23000,
                        0.16f,
                        0.84f));
                }

                RefrescarVistasRedYFlota();
                cmbRutaOrigen.SelectedItem = "ALM-01";
                cmbRutaDestino.SelectedItem = "DOM-ISL";
                EjecutarCalculoDijkstra();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Nodo No Conexo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pbMapaGrafo_Paint(object? sender, PaintEventArgs e)
        {
            _renderizadorGrafo.Dibujar(
                e.Graphics,
                pbMapaGrafo.ClientRectangle,
                _grafoLogistico,
                _ultimoResultadoDijkstra,
                _gestorFlota.ObtenerFlota(),
                _idNodoSeleccionadoGrafo,
                _idNodoDestinoEdicionGrafo);
        }

        private void pbMapaTransportes_Paint(object? sender, PaintEventArgs e)
        {
            _renderizadorGrafo.Dibujar(
                e.Graphics,
                pbMapaTransportes.ClientRectangle,
                _grafoLogistico,
                _ultimoResultadoDijkstra,
                _gestorFlota.ObtenerFlota(),
                null,
                null);
        }

        private void pbMapaGrafo_MouseMove(object? sender, MouseEventArgs e)
        {
            NodoDistribucion? nodo = _renderizadorGrafo.ObtenerNodoEnPunto(pbMapaGrafo.ClientRectangle, _grafoLogistico, e.Location);
            pbMapaGrafo.Cursor = nodo != null ? Cursors.Hand : Cursors.Default;
        }

        private void pbMapaGrafo_MouseClick(object? sender, MouseEventArgs e)
        {
            NodoDistribucion? nodo = _renderizadorGrafo.ObtenerNodoEnPunto(pbMapaGrafo.ClientRectangle, _grafoLogistico, e.Location);
            if (nodo == null)
            {
                return;
            }

            bool esDestinoSecundario = (e.Button == MouseButtons.Right || ModifierKeys.HasFlag(Keys.Shift))
                                       && !string.IsNullOrWhiteSpace(_idNodoSeleccionadoGrafo)
                                       && !string.Equals(_idNodoSeleccionadoGrafo, nodo.Id, StringComparison.OrdinalIgnoreCase);

            if (esDestinoSecundario)
            {
                _idNodoDestinoEdicionGrafo = nodo.Id;
                if (cmbEditDestino.Items.Contains(nodo.Id))
                {
                    cmbEditDestino.SelectedItem = nodo.Id;
                }
                pbMapaGrafo.Invalidate();
                ActualizarBarraEstado($"Destino de conexion seleccionado: {_idNodoSeleccionadoGrafo} -> {nodo.Id}.");
                return;
            }

            _idNodoSeleccionadoGrafo = nodo.Id;
            _idNodoDestinoEdicionGrafo = null;
            ActualizarPanelEdicionGrafo();
            pbMapaGrafo.Invalidate();
            ActualizarBarraEstado($"Vertice '{nodo.Id}' ({nodo.Nombre}) seleccionado para editar.");
        }

        private void ActualizarPanelEdicionGrafo()
        {
            NodoDistribucion? nodoSel = string.IsNullOrWhiteSpace(_idNodoSeleccionadoGrafo)
                ? null
                : _grafoLogistico.BuscarNodo(_idNodoSeleccionadoGrafo);

            bool haySeleccion = nodoSel != null;
            txtEditNodoNombre.Enabled = haySeleccion;
            cmbEditNodoTipo.Enabled = haySeleccion;
            btnGuardarVertice.Enabled = haySeleccion;
            cmbEditDestino.Enabled = haySeleccion;
            numEditDistancia.Enabled = haySeleccion;
            chkEditBidireccional.Enabled = haySeleccion;
            btnConectarVertice.Enabled = haySeleccion;
            btnDesconectarVertice.Enabled = haySeleccion;

            if (!haySeleccion || nodoSel == null)
            {
                _idNodoSeleccionadoGrafo = null;
                _idNodoDestinoEdicionGrafo = null;
                lblEditVerticeSel.Text = "Vertice: (clic en grafo)";
                txtEditNodoNombre.Clear();
                cmbEditDestino.Items.Clear();
                return;
            }

            lblEditVerticeSel.Text = $"Vertice: {nodoSel.Id}";
            txtEditNodoNombre.Text = nodoSel.Nombre;
            cmbEditNodoTipo.SelectedItem = nodoSel.Tipo;

            NodoDistribucion[] todos = _grafoLogistico.ObtenerTodosLosNodos();
            string[] otros = Array.FindAll(Array.ConvertAll(todos, n => n.Id), id => !string.Equals(id, nodoSel.Id, StringComparison.OrdinalIgnoreCase));
            ActualizarComboConservandoSeleccion(cmbEditDestino, otros);
            SincronizarDistanciaConexionSeleccionada();
        }

        private void cmbEditDestino_SelectedIndexChanged(object? sender, EventArgs e)
        {
            _idNodoDestinoEdicionGrafo = cmbEditDestino.SelectedItem?.ToString();
            SincronizarDistanciaConexionSeleccionada();
            pbMapaGrafo.Invalidate();
        }

        private void SincronizarDistanciaConexionSeleccionada()
        {
            if (string.IsNullOrWhiteSpace(_idNodoSeleccionadoGrafo))
            {
                return;
            }

            string? destino = cmbEditDestino.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(destino))
            {
                return;
            }

            int idxOrigen = _grafoLogistico.ObtenerIndiceNodo(_idNodoSeleccionadoGrafo);
            if (idxOrigen < 0)
            {
                return;
            }

            AristaVial[] adyacentes = _grafoLogistico.ObtenerAdyacentesPorIndice(idxOrigen);
            for (int i = 0; i < adyacentes.Length; i++)
            {
                if (string.Equals(adyacentes[i].IdDestino, destino, StringComparison.OrdinalIgnoreCase))
                {
                    decimal val = (decimal)adyacentes[i].DistanciaKm;
                    numEditDistancia.Value = Math.Clamp(val, numEditDistancia.Minimum, numEditDistancia.Maximum);
                    return;
                }
            }
        }

        private void btnGuardarVertice_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_idNodoSeleccionadoGrafo))
            {
                return;
            }

            NodoDistribucion? nodo = _grafoLogistico.BuscarNodo(_idNodoSeleccionadoGrafo);
            if (nodo == null)
            {
                return;
            }

            try
            {
                TipoNodoLogistico tipo = cmbEditNodoTipo.SelectedItem is TipoNodoLogistico t ? t : nodo.Tipo;
                nodo.ActualizarDatos(txtEditNodoNombre.Text, tipo, nodo.CodigoPostal);
                RefrescarVistasRedYFlota();
                ActualizarBarraEstado($"Vertice '{nodo.Id}' actualizado.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Editar Vertice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnConectarVertice_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_idNodoSeleccionadoGrafo))
            {
                return;
            }

            string? destino = cmbEditDestino.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(destino))
            {
                MessageBox.Show("Seleccione un vertice destino para conectar.", "Conexion de Vertices", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                double distancia = (double)numEditDistancia.Value;
                double tiempo = Math.Round(distancia * 1.15, 1);
                AristaVial arista = new AristaVial(_idNodoSeleccionadoGrafo, destino, distancia, tiempo);
                _grafoLogistico.AgregarArista(arista, chkEditBidireccional.Checked);
                RefrescarVistasRedYFlota();
                EjecutarCalculoDijkstra();
                ActualizarBarraEstado($"Conexion {_idNodoSeleccionadoGrafo} -> {destino} ({distancia:F1} km) guardada.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Conexion de Vertices", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDesconectarVertice_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_idNodoSeleccionadoGrafo))
            {
                return;
            }

            string? destino = cmbEditDestino.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(destino))
            {
                return;
            }

            if (_grafoLogistico.EliminarArista(_idNodoSeleccionadoGrafo, destino, chkEditBidireccional.Checked))
            {
                _ultimoResultadoDijkstra = null;
                RefrescarVistasRedYFlota();
                EjecutarCalculoDijkstra();
                ActualizarBarraEstado($"Conexion {_idNodoSeleccionadoGrafo} -> {destino} eliminada.");
            }
            else
            {
                MessageBox.Show($"No existe conexion directa de {_idNodoSeleccionadoGrafo} a {destino}.", "Desconectar Vertices", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void PaqueteParametros_Changed(object? sender, EventArgs e)
        {
            ActualizarVistaPreviaVolumetrica();
        }

        private void ActualizarVistaPreviaVolumetrica()
        {
            NivelUrgencia urgencia = cmbPaqUrgencia.SelectedItem is NivelUrgencia u ? u : NivelUrgencia.Estandar;
            CotizacionVolumetrica cot = PaqueteEnvio.CalcularCotizacion(
                (double)numPaqPeso.Value,
                (double)numPaqLargo.Value,
                (double)numPaqAncho.Value,
                (double)numPaqAlto.Value,
                urgencia);

            lblPreviewVolumetrico.Text =
                $"Vol: {cot.VolumenM3:F3} m3 | P.Vol: {cot.PesoVolumetricoKg:F1} kg\r\n" +
                $"Base: {cot.BaseCobro} ({cot.PesoFacturableKg:F1} kg)";
        }

        private void btnEncolarPaquete_Click(object? sender, EventArgs e)
        {
            try
            {
                string guia = txtPaqGuia.Text.Trim().ToUpperInvariant();
                if (!string.IsNullOrWhiteSpace(guia) && _indiceGuias.Buscar(guia, out _) != null)
                {
                    MessageBox.Show($"La guia '{guia}' ya existe en el sistema.", "Guia Duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                NivelUrgencia urgencia = (NivelUrgencia)(cmbPaqUrgencia.SelectedItem ?? NivelUrgencia.Estandar);
                string? origen = cmbPaqOrigen.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(origen))
                {
                    MessageBox.Show("Debe existir al menos un Almacen Central o Centro de Acopio como origen del paquete.", "Validacion de Paquete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                NodoDistribucion? nodoOrigen = _grafoLogistico.BuscarNodo(origen);
                if (nodoOrigen == null || nodoOrigen.Tipo == TipoNodoLogistico.DomicilioEntrega)
                {
                    MessageBox.Show("El origen de un paquete solo puede ser un Almacen Central o Centro de Acopio (no un domicilio).", "Validacion de Paquete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string destino = cmbPaqDestino.SelectedItem?.ToString() ?? ConfiguracionLogistica.Actual.NodoDestinoPorDefecto;

                if (string.Equals(origen, destino, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("El nodo de origen y el nodo de destino no pueden ser iguales.", "Validacion de Paquete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PaqueteEnvio paquete = new PaqueteEnvio(
                    guia,
                    (double)numPaqPeso.Value,
                    (double)numPaqLargo.Value,
                    (double)numPaqAncho.Value,
                    (double)numPaqAlto.Value,
                    (int)numPaqCp.Value,
                    urgencia,
                    destino,
                    origen);

                _indiceGuias.Insertar(paquete);
                _colaEntrada.Encolar(paquete);
                txtPaqGuia.Clear();
                RefrescarVistaColaPendiente();
                ActualizarBarraEstado($"Paquete '{paquete.NumeroGuia}' encolado ({paquete.IdNodoOrigen}->{paquete.IdNodoDestino}).");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validacion de Paquete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCargarLoteDemo_Click(object? sender, EventArgs e)
        {
            _proveedorEscenario.CargarLoteDespachoEjemplo(_colaEntrada, _indiceGuias);
            RefrescarVistaColaPendiente();
            ActualizarBarraEstado("Lote de ejemplo cargado en la cola de despacho.");
        }

        private void btnProcesarCola_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_colaEntrada.EstaVacia)
                {
                    MessageBox.Show("No hay paquetes en cola para asignar.", "Asignacion de Carga", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                PrioridadReparto prioridad = (PrioridadReparto)(cmbPrioridadReparto.SelectedItem ?? PrioridadReparto.UrgenciaFifo);

                ResultadoAsignacion[] resultados;
                if (chkFiltrarPorRuta.Checked)
                {
                    if (_ultimoResultadoDijkstra == null || !_ultimoResultadoDijkstra.EsAlcanzable)
                    {
                        MessageBox.Show("Calcule una ruta alcanzable en la pestana Dijkstra o desmarque el filtro de ruta.", "Filtro de Ruta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    resultados = _asignadorCarga.ProcesarDespachoPorRuta(_colaEntrada, _ultimoResultadoDijkstra, _pilaAuditoria, prioridad);
                }
                else
                {
                    resultados = _asignadorCarga.ProcesarColaDespacho(_colaEntrada, prioridad, _pilaAuditoria);
                }

                dgvResultadosAsignacion.Rows.Clear();
                dgvBitacoraTransporte.Rows.Clear();

                int asignados = 0;
                for (int i = 0; i < resultados.Length; i++)
                {
                    ResultadoAsignacion r = resultados[i];
                    if (r.Asignado)
                    {
                        asignados++;
                    }

                    string estadoTexto = r.Asignado ? "Asignado" : "Rechazado";
                    dgvResultadosAsignacion.Rows.Add(
                        r.NumeroGuia,
                        r.Urgencia.ToString(),
                        r.PesoKg.ToString("F1", CultureInfo.InvariantCulture),
                        r.VolumenM3.ToString("F2", CultureInfo.InvariantCulture),
                        estadoTexto,
                        r.IdVehiculoAsignado,
                        r.Observacion);

                    dgvBitacoraTransporte.Rows.Add(
                        r.NumeroGuia,
                        r.Urgencia.ToString(),
                        $"{r.PesoKg:F1} kg",
                        estadoTexto,
                        r.IdVehiculoAsignado,
                        r.Observacion);
                }

                RefrescarVistaColaPendiente();
                RefrescarVistasRedYFlota();
                string contexto = chkFiltrarPorRuta.Checked && _ultimoResultadoDijkstra != null
                    ? $" sobre ruta {_ultimoResultadoDijkstra.ObtenerRutaFormateada()} (retenidos en cola: {_colaEntrada.Cantidad})"
                    : string.Empty;
                ActualizarBarraEstado($"Despacho procesado: {asignados} de {resultados.Length} paquetes asignados{contexto}.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en Asignacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImportarJson_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialogo = new OpenFileDialog
            {
                Filter = "Archivo JSON (*.json)|*.json",
                Title = "Importar lote de paquetes desde JSON",
                InitialDirectory = AppContext.BaseDirectory
            };

            if (dialogo.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                ResultadoImportacionPaquetes res = _servicioJson.ImportarPaquetes(
                    dialogo.FileName,
                    _colaEntrada,
                    _indiceGuias,
                    _grafoLogistico);

                RefrescarVistaColaPendiente();
                string resumen = $"Leidos: {res.TotalLeidos} | Importados: {res.Importados} | Duplicados omitidos: {res.DuplicadosOmitidos} | Invalidos omitidos: {res.InvalidosOmitidos}";
                ActualizarBarraEstado($"Importacion JSON completada ({res.Importados} nuevos, {res.DuplicadosOmitidos} duplicados).");
                MessageBox.Show(resumen, "Importacion JSON", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al Importar JSON", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExportarJson_Click(object? sender, EventArgs e)
        {
            PaqueteEnvio[] pendientes = _colaEntrada.ObtenerElementosPendientes();
            if (pendientes.Length == 0)
            {
                MessageBox.Show("No hay paquetes en la cola para exportar.", "Exportar JSON", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ExportarJsonConDialogo("paquetes_pendientes.json", pendientes, "Cola de paquetes");
        }

        private void ExportarJsonConDialogo<T>(string nombreSugerido, T datos, string descripcion)
        {
            using SaveFileDialog dialogo = new SaveFileDialog
            {
                Filter = "Archivo JSON (*.json)|*.json",
                FileName = nombreSugerido,
                Title = $"Exportar {descripcion} a JSON"
            };

            if (dialogo.ShowDialog(this) == DialogResult.OK)
            {
                _servicioJson.ExportarJson(dialogo.FileName, datos);
                ActualizarBarraEstado($"{descripcion} exportados a {Path.GetFileName(dialogo.FileName)}.");
            }
        }

        private VehiculoFlota? ObtenerVehiculoSeleccionado()
        {
            if (dgvFlotaTransportes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un vehiculo en la tabla de estado y recorrido de camiones.", "Gestion de Transportes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            string id = dgvFlotaTransportes.SelectedRows[0].Cells[0].Value?.ToString() ?? string.Empty;
            return _gestorFlota.BuscarPorId(id);
        }

        private void btnEnviarVehiculoRuta_Click(object? sender, EventArgs e)
        {
            try
            {
                VehiculoFlota? vehiculo = ObtenerVehiculoSeleccionado();
                if (vehiculo == null)
                {
                    return;
                }

                string[] rutaVertices = ConstruirRutaVerticesCamion(vehiculo);
                vehiculo.EnviarARuta(rutaVertices);
                _pilaAuditoria.Registrar(new RegistroAuditoria(
                    TipoOperacionAuditoria.CambioEstado,
                    vehiculo.IdVehiculo,
                    EstadoPedido.Asignado,
                    EstadoPedido.EnRuta,
                    $"Salida a ruta por vertices: {string.Join(" -> ", rutaVertices)}"));
                RefrescarVistasRedYFlota();
                ActualizarBarraEstado($"Vehiculo '{vehiculo.IdVehiculo}' enviado a ruta: {string.Join(" -> ", rutaVertices)}.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Enviar a Ruta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string[] ConstruirRutaVerticesCamion(VehiculoFlota vehiculo)
        {
            PaqueteEnvio[] paquetes = vehiculo.ObtenerPaquetesAsignados();
            string[] destinos = new string[paquetes.Length];
            for (int i = 0; i < paquetes.Length; i++)
            {
                destinos[i] = paquetes[i].IdNodoDestino;
            }

            string[] rutaCompleta = _planificadorViajes.ConstruirRutaVertices(
                _grafoLogistico,
                _motorDijkstra,
                _reconstructorRuta,
                vehiculo.IdNodoActual,
                destinos);

            if (rutaCompleta.Length == 1 && _ultimoResultadoDijkstra != null && _ultimoResultadoDijkstra.EsAlcanzable && _ultimoResultadoDijkstra.RutaNodos.Length > 1)
            {
                return _ultimoResultadoDijkstra.RutaNodos;
            }

            return rutaCompleta;
        }

        private void btnAvanzarVertice_Click(object? sender, EventArgs e)
        {
            VehiculoFlota[] flota = _gestorFlota.ObtenerFlota();
            int enRuta = 0;
            for (int i = 0; i < flota.Length; i++)
            {
                if (flota[i].Estado == EstadoVehiculo.EnRuta)
                {
                    enRuta++;
                }
            }

            if (enRuta == 0)
            {
                MessageBox.Show("No hay camiones con estado EnRuta para avanzar.", "Avanzar Vertice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int avanzados = AvanzarCamionesEnRuta(out string ultimoResumen);
            if (avanzados > 0)
            {
                RefrescarVistasRedYFlota();
                ActualizarBarraEstado(avanzados == 1
                    ? ultimoResumen
                    : $"{avanzados} camiones EnRuta avanzaron al siguiente vertice.");
            }
            else
            {
                MessageBox.Show("Los camiones EnRuta ya llegaron al ultimo vertice de su ruta.", "Ruta Completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private int AvanzarCamionesEnRuta(out string ultimoResumen)
        {
            VehiculoFlota[] flota = _gestorFlota.ObtenerFlota();
            int avanzados = 0;
            ultimoResumen = string.Empty;

            for (int i = 0; i < flota.Length; i++)
            {
                VehiculoFlota v = flota[i];
                if (v.Estado != EstadoVehiculo.EnRuta || !v.PuedeAvanzarVertice)
                {
                    continue;
                }

                if (v.AvanzarSiguienteVertice())
                {
                    string notaEntrega = v.UltimosPaquetesEntregados > 0
                        ? $" | Entregados en {v.IdNodoActual}: {v.UltimosPaquetesEntregados} caja(s)"
                        : string.Empty;
                    _pilaAuditoria.Registrar(new RegistroAuditoria(
                        TipoOperacionAuditoria.CambioEstado,
                        v.IdVehiculo,
                        EstadoPedido.EnRuta,
                        v.UltimosPaquetesEntregados > 0 ? EstadoPedido.Entregado : EstadoPedido.EnRuta,
                        $"Avance a vertice {v.IdNodoActual}{notaEntrega} | Rastro: {v.ObtenerRastroFormateado()}"));

                    ultimoResumen = $"'{v.IdVehiculo}' avanzo a '{v.IdNodoActual}'{notaEntrega} | Rastro: {v.ObtenerRastroFormateado()}";
                    avanzados++;
                }
            }

            return avanzados;
        }

        private void chkTransAutoPaso_CheckedChanged(object? sender, EventArgs e)
        {
            _timerAutoPaso.Enabled = chkTransAutoPaso.Checked;
        }

        private void btnIrATransportes_Click(object? sender, EventArgs e)
        {
            string? idSel = dgvEstadoCargaFlota.SelectedRows.Count > 0
                ? dgvEstadoCargaFlota.SelectedRows[0].Cells[0].Value?.ToString()
                : null;
            RestaurarSeleccionVehiculo(dgvFlotaTransportes, idSel);
            tabPrincipal.SelectedTab = tabTransportes;
            pbMapaTransportes.Invalidate();
        }

        private void btnIrARuteoDijkstra_Click(object? sender, EventArgs e)
        {
            tabPrincipal.SelectedTab = tabRuteoDijkstra;
            pbMapaGrafo.Invalidate();
        }

        private void dgvFlotaTransportes_SelectionChanged(object? sender, EventArgs e)
        {
            if (_actualizandoGridsFlota)
            {
                return;
            }

            if (chkFiltrarHistVehiculo.Checked)
            {
                RefrescarHistorialAuditoriaInline();
            }
        }

        private void chkFiltrarHistVehiculo_CheckedChanged(object? sender, EventArgs e)
        {
            RefrescarHistorialAuditoriaInline();
        }

        private void TimerAutoPaso_Tick(object? sender, EventArgs e)
        {
            int avanzados = AvanzarCamionesEnRuta(out string ultimoResumen);
            if (avanzados > 0)
            {
                RefrescarVistasRedYFlota();
                ActualizarBarraEstado(avanzados == 1
                    ? ultimoResumen
                    : $"{avanzados} camiones EnRuta avanzaron al siguiente vertice.");
            }
            else
            {
                chkTransAutoPaso.Checked = false;
            }
        }

        private void btnRegresarVehiculo_Click(object? sender, EventArgs e)
        {
            try
            {
                VehiculoFlota? vehiculo = ObtenerVehiculoSeleccionado();
                if (vehiculo == null)
                {
                    return;
                }

                string nodoPrevio = vehiculo.IdNodoActual;
                vehiculo.CompletarRutaYRegresar(vehiculo.IdNodoBase);
                _pilaAuditoria.Registrar(new RegistroAuditoria(
                    TipoOperacionAuditoria.CambioEstado,
                    vehiculo.IdVehiculo,
                    EstadoPedido.EnRuta,
                    EstadoPedido.Entregado,
                    $"Ruta completada desde {nodoPrevio}; regreso disponible a base {vehiculo.IdNodoActual}"));
                RefrescarVistasRedYFlota();
                ActualizarBarraEstado($"Vehiculo '{vehiculo.IdVehiculo}' completo ruta y regreso disponible a '{vehiculo.IdNodoActual}'.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Completar Ruta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAlternarReparacion_Click(object? sender, EventArgs e)
        {
            try
            {
                VehiculoFlota? vehiculo = ObtenerVehiculoSeleccionado();
                if (vehiculo == null)
                {
                    return;
                }

                bool ponerEnReparacion = vehiculo.Estado != EstadoVehiculo.EnReparacion;
                vehiculo.EstablecerEnReparacion(ponerEnReparacion);
                _pilaAuditoria.Registrar(new RegistroAuditoria(
                    TipoOperacionAuditoria.CambioEstado,
                    vehiculo.IdVehiculo,
                    ponerEnReparacion ? EstadoPedido.Registrado : EstadoPedido.Cancelado,
                    ponerEnReparacion ? EstadoPedido.Cancelado : EstadoPedido.Registrado,
                    $"Estado de flota cambiado a {vehiculo.Estado} en {vehiculo.IdNodoActual}"));
                RefrescarVistasRedYFlota();
                ActualizarBarraEstado($"Vehiculo '{vehiculo.IdVehiculo}' cambiado a estado {vehiculo.Estado}.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Estado de Vehiculo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDescargarFlota_Click(object? sender, EventArgs e)
        {
            _gestorFlota.DescargarTodaLaFlota();
            dgvResultadosAsignacion.Rows.Clear();
            dgvBitacoraTransporte.Rows.Clear();
            RefrescarVistasRedYFlota();
            ActualizarBarraEstado("Todos los vehiculos han sido descargados.");
        }

        private async void btnEjecutarBenchmark_Click(object? sender, EventArgs e)
        {
            btnEjecutarBenchmark.Enabled = false;
            btnExportarCsv.Enabled = false;
            btnExportarGrafica.Enabled = false;
            pbProgresoBenchmark.Visible = true;
            lblEstadoBenchmark.Text = "Iniciando banco de pruebas empirico...";
            Cursor = Cursors.WaitCursor;

            try
            {
                CriterioOrdenamiento criterio = (CriterioOrdenamiento)(cmbCriterioOrden.SelectedItem ?? CriterioOrdenamiento.PesoKg);
                int metodoIndex = cmbMetodoBusqueda.SelectedIndex;
                int consultas = (int)numConsultasBusqueda.Value;
                IProgress<string> progreso = new Progress<string>(mensaje => lblEstadoBenchmark.Text = mensaje);

                (ResultadoBenchmarkOrdenamiento[] ordenamiento, ResultadoBenchmarkBusqueda[] busqueda) resultado =
                    await Task.Run(() =>
                    {
                        ResultadoBenchmarkOrdenamiento[] ord = _bancoPruebas.EjecutarSuiteOrdenamiento(criterio, null, progreso);
                        ResultadoBenchmarkBusqueda[] bus;

                        switch (metodoIndex)
                        {
                            case 1:
                                using (TablaHashPaquetes tablaHash = new TablaHashPaquetes())
                                {
                                    bus = _bancoPruebas.EjecutarSuiteBusqueda(consultas, tablaHash, null, progreso);
                                }
                                break;
                            case 2:
                                bus = _bancoPruebas.EjecutarSuiteBusqueda(consultas, null, null, progreso);
                                break;
                            case 3:
                                using (ArbolBinarioBusquedaPaquetes abb = new ArbolBinarioBusquedaPaquetes())
                                {
                                    bus = _bancoPruebas.EjecutarSuiteBusqueda(consultas, abb, null, progreso);
                                }
                                break;
                            default:
                                bus = _bancoPruebas.EjecutarSuiteBusquedaCompleta(consultas, null, progreso);
                                break;
                        }

                        return (ord, bus);
                    });

                _ultimosResultadosOrdenamiento = resultado.ordenamiento;
                _ultimosResultadosBusqueda = resultado.busqueda;

                dgvBenchmarkOrdenamiento.Rows.Clear();
                for (int i = 0; i < _ultimosResultadosOrdenamiento.Length; i++)
                {
                    ResultadoBenchmarkOrdenamiento r = _ultimosResultadosOrdenamiento[i];
                    double ratio = r.ValorTeoricoNLogN > 0 ? r.Comparaciones / r.ValorTeoricoNLogN : 0;
                    dgvBenchmarkOrdenamiento.Rows.Add(
                        r.CantidadElementos.ToString("N0"),
                        r.Criterio.ToString(),
                        r.TiempoRealMs.ToString("F2", CultureInfo.InvariantCulture),
                        r.TiempoCpuMs.ToString("F2", CultureInfo.InvariantCulture),
                        r.Comparaciones.ToString("N0"),
                        r.Intercambios.ToString("N0"),
                        r.ValorTeoricoNLogN.ToString("N0"),
                        ratio.ToString("F2", CultureInfo.InvariantCulture) + "x",
                        r.MemoriaEstimadaKb.ToString("F1", CultureInfo.InvariantCulture),
                        r.OrdenVerificado ? "Si" : "No");
                }

                dgvBenchmarkBusqueda.Rows.Clear();
                for (int i = 0; i < _ultimosResultadosBusqueda.Length; i++)
                {
                    ResultadoBenchmarkBusqueda b = _ultimosResultadosBusqueda[i];
                    dgvBenchmarkBusqueda.Rows.Add(
                        b.CantidadElementos.ToString("N0"),
                        b.MetodoComparado,
                        b.TiempoSecuencialMs.ToString("F2", CultureInfo.InvariantCulture),
                        b.TiempoIndexadoMs.ToString("F3", CultureInfo.InvariantCulture),
                        b.ComparacionesSecuencial.ToString("N0"),
                        b.ComparacionesIndexado.ToString("N0"),
                        $"{b.FactorAceleracion:F1}x");
                }

                pbGraficaBenchmark.Invalidate();
                string resumen = _bancoPruebas.GenerarResumenEjecutivo(_ultimosResultadosOrdenamiento, _ultimosResultadosBusqueda);
                lblEstadoBenchmark.Text = resumen;
                ActualizarBarraEstado("Banco de pruebas empirico finalizado.");
            }
            catch (Exception ex)
            {
                lblEstadoBenchmark.Text = "Error en ejecucion.";
                MessageBox.Show(ex.Message, "Error en Benchmark", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                pbProgresoBenchmark.Visible = false;
                btnEjecutarBenchmark.Enabled = true;
                btnExportarCsv.Enabled = true;
                btnExportarGrafica.Enabled = true;
            }
        }

        private void btnExportarGrafica_Click(object? sender, EventArgs e)
        {
            if (_ultimosResultadosOrdenamiento.Length == 0 && _ultimosResultadosBusqueda.Length == 0)
            {
                MessageBox.Show("Primero ejecute el benchmark para poder exportar la grafica.", "Exportar PNG", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog dialogo = new SaveFileDialog
            {
                Filter = "Imagen PNG (*.png)|*.png",
                FileName = "grafica_benchmark_logistica.png",
                Title = "Guardar grafica comparativa de rendimiento"
            };

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                using Bitmap bmp = new Bitmap(1200, 820);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    _renderizadorBenchmark.Dibujar(g, new Rectangle(0, 0, bmp.Width, bmp.Height), _ultimosResultadosOrdenamiento, _ultimosResultadosBusqueda);
                }
                bmp.Save(dialogo.FileName, System.Drawing.Imaging.ImageFormat.Png);
                ActualizarBarraEstado($"Grafica exportada a {Path.GetFileName(dialogo.FileName)}.");
            }
        }

        private void btnExportarCsv_Click(object? sender, EventArgs e)
        {
            if (_ultimosResultadosOrdenamiento.Length == 0 && _ultimosResultadosBusqueda.Length == 0)
            {
                MessageBox.Show("Primero ejecute el benchmark para poder exportar resultados.", "Exportar CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog dialogo = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = "benchmark_logistica.csv",
                Title = "Guardar resultados del banco de pruebas"
            };

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                string contenido = _bancoPruebas.GenerarReporteCsv(_ultimosResultadosOrdenamiento, _ultimosResultadosBusqueda);
                File.WriteAllText(dialogo.FileName, contenido, Encoding.UTF8);
                ActualizarBarraEstado($"Resultados exportados a {Path.GetFileName(dialogo.FileName)}.");
            }
        }

        private void pbGraficaBenchmark_Paint(object? sender, PaintEventArgs e)
        {
            _renderizadorBenchmark.Dibujar(
                e.Graphics,
                pbGraficaBenchmark.ClientRectangle,
                _ultimosResultadosOrdenamiento,
                _ultimosResultadosBusqueda);
        }

        private void LiberarRecursosDominio()
        {
            _timerAutoPaso.Stop();
            _timerAutoPaso.Dispose();
            _grafoLogistico.Dispose();
            _gestorFlota.Dispose();
            _colaEntrada.Dispose();
            _indiceGuias.Dispose();
            _pilaAuditoria.Dispose();
        }
    }
}
