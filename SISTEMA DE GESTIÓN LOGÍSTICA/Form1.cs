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
        private readonly IAsignadorCarga _asignadorCarga;
        private readonly ColaPrioridadDespacho _colaEntrada;
        private readonly PilaAuditoria _pilaAuditoria;
        private readonly IReconstructorRuta _reconstructorRuta;
        private readonly OrdenadorQuickSort _ordenadorQuickSort;
        private readonly BuscadorSecuencialYBinario _buscador;
        private readonly BancoPruebasRendimiento _bancoPruebas;
        private readonly ProveedorEscenarioLogistico _proveedorEscenario;
        private readonly RenderizadorGrafo _renderizadorGrafo;
        private readonly RenderizadorGraficaBenchmark _renderizadorBenchmark;

        private ResultadoDijkstra? _ultimoResultadoDijkstra;
        private ResultadoBenchmarkOrdenamiento[] _ultimosResultadosOrdenamiento;
        private ResultadoBenchmarkBusqueda[] _ultimosResultadosBusqueda;

        public Form1()
        {
            InitializeComponent();

            _grafoLogistico = new GrafoPonderadoLogistico();
            _motorDijkstra = new MotorDijkstra();
            _gestorFlota = new GestorFlotaVehicular();
            _asignadorCarga = new AsignadorCargaVehicular(_gestorFlota);
            _colaEntrada = new ColaPrioridadDespacho();
            _pilaAuditoria = new PilaAuditoria();
            _reconstructorRuta = new ReconstructorRutaRecursiva();
            _ordenadorQuickSort = new OrdenadorQuickSort();
            _buscador = new BuscadorSecuencialYBinario();
            _bancoPruebas = new BancoPruebasRendimiento(_ordenadorQuickSort, _buscador);
            _proveedorEscenario = new ProveedorEscenarioLogistico();
            _renderizadorGrafo = new RenderizadorGrafo();
            _renderizadorBenchmark = new RenderizadorGraficaBenchmark();

            _ultimosResultadosOrdenamiento = Array.Empty<ResultadoBenchmarkOrdenamiento>();
            _ultimosResultadosBusqueda = Array.Empty<ResultadoBenchmarkBusqueda>();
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
            cmbPaqUrgencia.DataSource = Enum.GetValues(typeof(NivelUrgencia));
            cmbCriterioOrden.DataSource = Enum.GetValues(typeof(CriterioOrdenamiento));
        }

        private void RestaurarEscenarioCompleto()
        {
            _proveedorEscenario.CargarRedInicial(_grafoLogistico);
            _proveedorEscenario.CargarFlotaInicial(_gestorFlota);
            _proveedorEscenario.CargarLoteDespachoEjemplo(_colaEntrada);
            _pilaAuditoria.Limpiar();
            _ultimoResultadoDijkstra = null;

            RefrescarVistasRedYFlota();
            RefrescarVistaColaPendiente();
            dgvResultadosAsignacion.Rows.Clear();
            dgvTrazaDijkstra.Rows.Clear();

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
                    a.TiempoEstimadoMin.ToString("F1", CultureInfo.InvariantCulture),
                    a.CostoPeaje.ToString("F2", CultureInfo.InvariantCulture));
            }

            dgvFlota.Rows.Clear();
            dgvEstadoCargaFlota.Rows.Clear();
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
                    $"{v.PesoActualKg:F1} / {v.CapacidadPesoKg:F1}",
                    $"{v.PorcentajeUsoPeso:F1}%",
                    $"{v.VolumenActualM3:F2} / {v.CapacidadVolumenUtilM3:F2} util",
                    v.CantidadPaquetes);
            }

            string[] idsNodos = new string[nodos.Length];
            for (int i = 0; i < nodos.Length; i++)
            {
                idsNodos[i] = nodos[i].Id;
            }

            ActualizarComboConservandoSeleccion(cmbAristaOrigen, idsNodos);
            ActualizarComboConservandoSeleccion(cmbAristaDestino, idsNodos);
            ActualizarComboConservandoSeleccion(cmbRutaOrigen, idsNodos);
            ActualizarComboConservandoSeleccion(cmbRutaDestino, idsNodos);
            ActualizarComboConservandoSeleccion(cmbPaqDestino, idsNodos);

            pbMapaGrafo.Invalidate();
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
            grpAgregarPaqueteCola.Text = $"Entrada de Paquetes (pendientes: {_colaEntrada.Cantidad})";

            dgvColaPendiente.Rows.Clear();
            PaqueteEnvio[] pendientes = _colaEntrada.ObtenerElementosPendientes();
            for (int i = 0; i < pendientes.Length; i++)
            {
                PaqueteEnvio p = pendientes[i];
                dgvColaPendiente.Rows.Add(
                    p.NumeroGuia,
                    p.Urgencia.ToString(),
                    p.PesoKg.ToString("F1", CultureInfo.InvariantCulture),
                    p.IdNodoDestino);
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

                AristaVial arista = new AristaVial(origen, destino, distancia, tiempo, Math.Round(distancia * 1.25, 2));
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
                string nodoBase = _grafoLogistico.CantidadNodos > 0 ? _grafoLogistico.ObtenerNodoPorIndice(0).Id : "ALM-01";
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
                    lblResumenRuta.Text = $"Ruta optima: {_ultimoResultadoDijkstra.ObtenerRutaFormateada()} | Distancia: {_ultimoResultadoDijkstra.DistanciaTotalKm:F1} km | Tiempo: {_ultimoResultadoDijkstra.TiempoTotalEstimadoMin:F1} min | Calculo: {_ultimoResultadoDijkstra.TiempoCalculoMicrosegundos} us";
                }
                else
                {
                    lblResumenRuta.Text = $"Sin conexion disponible entre {origen} y {destino} (grafo no conexo).";
                }

                pbMapaGrafo.Invalidate();
                ActualizarBarraEstado($"Dijkstra ejecutado de {origen} a {destino}.");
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
            _renderizadorGrafo.Dibujar(e.Graphics, pbMapaGrafo.ClientRectangle, _grafoLogistico, _ultimoResultadoDijkstra);
        }

        private void PaqueteParametros_Changed(object? sender, EventArgs e)
        {
            ActualizarVistaPreviaVolumetrica();
        }

        private void ActualizarVistaPreviaVolumetrica()
        {
            double peso = (double)numPaqPeso.Value;
            double largo = (double)numPaqLargo.Value;
            double ancho = (double)numPaqAncho.Value;
            double alto = (double)numPaqAlto.Value;
            NivelUrgencia urgencia = cmbPaqUrgencia.SelectedItem is NivelUrgencia u ? u : NivelUrgencia.Estandar;

            double volM3 = (largo * ancho * alto) / 1000000.0;
            double pesoVol = (largo * ancho * alto) / PaqueteEnvio.FactorDivisorVolumetrico;
            double facturable = Math.Max(peso, pesoVol);
            string baseCobro = pesoVol > peso ? "Volumetrico" : "Peso Real";
            double mult = urgencia switch
            {
                NivelUrgencia.Express => 1.50,
                NivelUrgencia.Prioritario => 1.25,
                _ => 1.00
            };
            double costo = facturable * PaqueteEnvio.TarifaBaseMxnPorKg * mult;

            lblPreviewVolumetrico.Text =
                $"Vol: {volM3:F3} m3 | P.Vol: {pesoVol:F1} kg (L*A*H/5000)\r\n" +
                $"Cobro: {baseCobro} ({facturable:F1} kg) | Tarifa: ${costo:N2} MXN";
        }

        private void btnEncolarPaquete_Click(object? sender, EventArgs e)
        {
            try
            {
                NivelUrgencia urgencia = (NivelUrgencia)(cmbPaqUrgencia.SelectedItem ?? NivelUrgencia.Estandar);
                string destino = cmbPaqDestino.SelectedItem?.ToString() ?? "DOM-01";

                PaqueteEnvio paquete = new PaqueteEnvio(
                    txtPaqGuia.Text,
                    (double)numPaqPeso.Value,
                    (double)numPaqLargo.Value,
                    (double)numPaqAncho.Value,
                    (double)numPaqAlto.Value,
                    (int)numPaqCp.Value,
                    urgencia,
                    destino);

                _colaEntrada.Encolar(paquete);
                txtPaqGuia.Clear();
                RefrescarVistaColaPendiente();
                ActualizarBarraEstado($"Paquete '{paquete.NumeroGuia}' encolado ({paquete.BaseCobro}: ${paquete.CostoEnvioMxn:N2} MXN).");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validacion de Paquete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCargarLoteDemo_Click(object? sender, EventArgs e)
        {
            _proveedorEscenario.CargarLoteDespachoEjemplo(_colaEntrada);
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

                ResultadoAsignacion[] resultados = _asignadorCarga.ProcesarColaDespacho(_colaEntrada, _pilaAuditoria);
                dgvResultadosAsignacion.Rows.Clear();

                int asignados = 0;
                for (int i = 0; i < resultados.Length; i++)
                {
                    ResultadoAsignacion r = resultados[i];
                    if (r.Asignado)
                    {
                        asignados++;
                    }

                    dgvResultadosAsignacion.Rows.Add(
                        r.NumeroGuia,
                        r.Urgencia.ToString(),
                        r.PesoKg.ToString("F1", CultureInfo.InvariantCulture),
                        r.VolumenM3.ToString("F2", CultureInfo.InvariantCulture),
                        r.Asignado ? "Asignado" : "Rechazado",
                        r.IdVehiculoAsignado,
                        r.Observacion);
                }

                RefrescarVistaColaPendiente();
                RefrescarVistasRedYFlota();
                ActualizarBarraEstado($"Despacho procesado: {asignados} de {resultados.Length} paquetes asignados.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en Asignacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDescargarFlota_Click(object? sender, EventArgs e)
        {
            _gestorFlota.DescargarTodaLaFlota();
            dgvResultadosAsignacion.Rows.Clear();
            RefrescarVistasRedYFlota();
            ActualizarBarraEstado("Todos los vehiculos han sido descargados.");
        }

        private void btnPlanificarViajes_Click(object? sender, EventArgs e)
        {
            PaqueteEnvio[] pendientes = _colaEntrada.ObtenerElementosPendientes();
            string ruta = _ultimoResultadoDijkstra != null && _ultimoResultadoDijkstra.EsAlcanzable
                ? $"{_ultimoResultadoDijkstra.ObtenerRutaFormateada()} ({_ultimoResultadoDijkstra.DistanciaTotalKm:F1} km)"
                : "ALM-01 -> ACO-03 -> DOM-02 (560.0 km)";

            using FormPlanViajes ventana = new FormPlanViajes(pendientes, _bancoPruebas, ruta);
            ventana.ShowDialog(this);
        }

        private void btnHistorialAuditoria_Click(object? sender, EventArgs e)
        {
            RegistroAuditoria[] historial = _pilaAuditoria.ObtenerHistorial();

            if (historial.Length == 0)
            {
                MessageBox.Show("Todavia no hay operaciones registradas.", "Historial de Auditoria", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using FormHistorialAuditoria ventana = new FormHistorialAuditoria(historial);
            ventana.ShowDialog(this);
        }

        private async void btnEjecutarBenchmark_Click(object? sender, EventArgs e)
        {
            btnEjecutarBenchmark.Enabled = false;
            btnExportarCsv.Enabled = false;
            lblEstadoBenchmark.Text = "Ejecutando pruebas de 10k, 50k y 100k registros...";
            Cursor = Cursors.WaitCursor;

            try
            {
                CriterioOrdenamiento criterio = (CriterioOrdenamiento)(cmbCriterioOrden.SelectedItem ?? CriterioOrdenamiento.PesoKg);
                int consultas = (int)numConsultasBusqueda.Value;

                (ResultadoBenchmarkOrdenamiento[] ordenamiento, ResultadoBenchmarkBusqueda[] busqueda) resultado =
                    await Task.Run(() =>
                    {
                        ResultadoBenchmarkOrdenamiento[] ord = _bancoPruebas.EjecutarSuiteOrdenamiento(criterio);
                        using TablaHashPaquetes tablaHash = new TablaHashPaquetes();
                        ResultadoBenchmarkBusqueda[] bus = _bancoPruebas.EjecutarSuiteBusqueda(consultas, tablaHash);
                        return (ord, bus);
                    });

                _ultimosResultadosOrdenamiento = resultado.ordenamiento;
                _ultimosResultadosBusqueda = resultado.busqueda;

                dgvBenchmarkOrdenamiento.Rows.Clear();
                for (int i = 0; i < _ultimosResultadosOrdenamiento.Length; i++)
                {
                    ResultadoBenchmarkOrdenamiento r = _ultimosResultadosOrdenamiento[i];
                    dgvBenchmarkOrdenamiento.Rows.Add(
                        r.CantidadElementos.ToString("N0"),
                        r.Criterio.ToString(),
                        r.TiempoRealMs.ToString("F2", CultureInfo.InvariantCulture),
                        r.TiempoCpuMs.ToString("F2", CultureInfo.InvariantCulture),
                        r.Comparaciones.ToString("N0"),
                        r.Intercambios.ToString("N0"),
                        r.ValorTeoricoNLogN.ToString("N0"),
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
                lblEstadoBenchmark.Text = "Pruebas completadas correctamente.";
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
                btnEjecutarBenchmark.Enabled = true;
                btnExportarCsv.Enabled = true;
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
            _grafoLogistico.Dispose();
            _gestorFlota.Dispose();
            _colaEntrada.Dispose();
            _pilaAuditoria.Dispose();
        }
    }
}
