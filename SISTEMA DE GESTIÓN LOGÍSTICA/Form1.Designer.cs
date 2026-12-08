namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            if (disposing)
            {
                LiberarRecursosDominio();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            barraEstado = new StatusStrip();
            lblEstadoGeneral = new ToolStripStatusLabel();
            tabPrincipal = new TabControl();
            tabRedLogistica = new TabPage();
            grpTablaFlota = new GroupBox();
            dgvFlota = new DataGridView();
            colFlotaId = new DataGridViewTextBoxColumn();
            colFlotaModelo = new DataGridViewTextBoxColumn();
            colFlotaPlaca = new DataGridViewTextBoxColumn();
            colFlotaCapPeso = new DataGridViewTextBoxColumn();
            colFlotaCargaActual = new DataGridViewTextBoxColumn();
            colFlotaUso = new DataGridViewTextBoxColumn();
            colFlotaPaquetes = new DataGridViewTextBoxColumn();
            grpTablaAristas = new GroupBox();
            dgvAristas = new DataGridView();
            colAriOrigen = new DataGridViewTextBoxColumn();
            colAriDestino = new DataGridViewTextBoxColumn();
            colAriDistancia = new DataGridViewTextBoxColumn();
            colAriTiempo = new DataGridViewTextBoxColumn();
            colAriPeaje = new DataGridViewTextBoxColumn();
            grpTablaNodos = new GroupBox();
            dgvNodos = new DataGridView();
            colNodoId = new DataGridViewTextBoxColumn();
            colNodoNombre = new DataGridViewTextBoxColumn();
            colNodoTipo = new DataGridViewTextBoxColumn();
            colNodoCp = new DataGridViewTextBoxColumn();
            grpNuevoVehiculo = new GroupBox();
            btnRestaurarEscenario = new Button();
            btnAgregarVehiculo = new Button();
            numVehVolumen = new NumericUpDown();
            lblVehVolumen = new Label();
            numVehPeso = new NumericUpDown();
            lblVehPeso = new Label();
            txtVehPlaca = new TextBox();
            lblVehPlaca = new Label();
            txtVehModelo = new TextBox();
            lblVehModelo = new Label();
            txtVehId = new TextBox();
            lblVehId = new Label();
            grpNuevaArista = new GroupBox();
            btnEliminarArista = new Button();
            btnAgregarArista = new Button();
            chkAristaBidireccional = new CheckBox();
            numAristaTiempo = new NumericUpDown();
            lblAristaTiempo = new Label();
            numAristaDistancia = new NumericUpDown();
            lblAristaDistancia = new Label();
            cmbAristaDestino = new ComboBox();
            lblAristaDestino = new Label();
            cmbAristaOrigen = new ComboBox();
            lblAristaOrigen = new Label();
            grpNuevoNodo = new GroupBox();
            btnEliminarNodo = new Button();
            btnAgregarNodo = new Button();
            numNodoY = new NumericUpDown();
            lblNodoY = new Label();
            numNodoX = new NumericUpDown();
            lblNodoX = new Label();
            numNodoCp = new NumericUpDown();
            lblNodoCp = new Label();
            cmbNodoTipo = new ComboBox();
            lblNodoTipo = new Label();
            txtNodoNombre = new TextBox();
            lblNodoNombre = new Label();
            txtNodoId = new TextBox();
            lblNodoId = new Label();
            tabRuteoDijkstra = new TabPage();
            grpTrazaDijkstra = new GroupBox();
            dgvTrazaDijkstra = new DataGridView();
            colTrazaIter = new DataGridViewTextBoxColumn();
            colTrazaNodo = new DataGridViewTextBoxColumn();
            colTrazaDist = new DataGridViewTextBoxColumn();
            colTrazaRelaj = new DataGridViewTextBoxColumn();
            colTrazaVector = new DataGridViewTextBoxColumn();
            grpMapaRed = new GroupBox();
            pbMapaGrafo = new PictureBox();
            grpControlDijkstra = new GroupBox();
            lblResumenRuta = new Label();
            btnProbarNodoAislado = new Button();
            btnCalcularRuta = new Button();
            cmbRutaDestino = new ComboBox();
            lblRutaDestino = new Label();
            cmbRutaOrigen = new ComboBox();
            lblRutaOrigen = new Label();
            tabAsignacionCarga = new TabPage();
            grpEstadoVehiculosCarga = new GroupBox();
            dgvEstadoCargaFlota = new DataGridView();
            colEstVehId = new DataGridViewTextBoxColumn();
            colEstVehModelo = new DataGridViewTextBoxColumn();
            colEstVehPeso = new DataGridViewTextBoxColumn();
            colEstVehUsoPeso = new DataGridViewTextBoxColumn();
            colEstVehVol = new DataGridViewTextBoxColumn();
            colEstVehPaq = new DataGridViewTextBoxColumn();
            grpResultadosAsignacion = new GroupBox();
            dgvResultadosAsignacion = new DataGridView();
            colAsigGuia = new DataGridViewTextBoxColumn();
            colAsigUrgencia = new DataGridViewTextBoxColumn();
            colAsigPeso = new DataGridViewTextBoxColumn();
            colAsigVol = new DataGridViewTextBoxColumn();
            colAsigEstado = new DataGridViewTextBoxColumn();
            colAsigVehiculo = new DataGridViewTextBoxColumn();
            colAsigObs = new DataGridViewTextBoxColumn();
            grpAccionesAsignacion = new GroupBox();
            dgvColaPendiente = new DataGridView();
            colPendGuia = new DataGridViewTextBoxColumn();
            colPendUrgencia = new DataGridViewTextBoxColumn();
            colPendPeso = new DataGridViewTextBoxColumn();
            colPendDestino = new DataGridViewTextBoxColumn();
            btnDescargarFlota = new Button();
            btnProcesarCola = new Button();
            btnPlanificarViajes = new Button();
            btnHistorialAuditoria = new Button();
            lblInfoIntegracion = new Label();
            grpAgregarPaqueteCola = new GroupBox();
            lblPreviewVolumetrico = new Label();
            btnCargarLoteDemo = new Button();
            btnEncolarPaquete = new Button();
            cmbPaqDestino = new ComboBox();
            lblPaqDestino = new Label();
            cmbPaqUrgencia = new ComboBox();
            lblPaqUrgencia = new Label();
            numPaqCp = new NumericUpDown();
            lblPaqCp = new Label();
            numPaqAlto = new NumericUpDown();
            numPaqAncho = new NumericUpDown();
            numPaqLargo = new NumericUpDown();
            lblPaqDimensiones = new Label();
            numPaqPeso = new NumericUpDown();
            lblPaqPeso = new Label();
            txtPaqGuia = new TextBox();
            lblPaqGuia = new Label();
            tabBenchmarks = new TabPage();
            grpGraficaRendimiento = new GroupBox();
            pbGraficaBenchmark = new PictureBox();
            grpResultadosBusqueda = new GroupBox();
            dgvBenchmarkBusqueda = new DataGridView();
            colBusN = new DataGridViewTextBoxColumn();
            colBusMetodo = new DataGridViewTextBoxColumn();
            colBusSecMs = new DataGridViewTextBoxColumn();
            colBusIndMs = new DataGridViewTextBoxColumn();
            colBusCompSec = new DataGridViewTextBoxColumn();
            colBusCompInd = new DataGridViewTextBoxColumn();
            colBusAcel = new DataGridViewTextBoxColumn();
            grpResultadosOrdenamiento = new GroupBox();
            dgvBenchmarkOrdenamiento = new DataGridView();
            colOrdN = new DataGridViewTextBoxColumn();
            colOrdCriterio = new DataGridViewTextBoxColumn();
            colOrdRealMs = new DataGridViewTextBoxColumn();
            colOrdCpuMs = new DataGridViewTextBoxColumn();
            colOrdComp = new DataGridViewTextBoxColumn();
            colOrdInter = new DataGridViewTextBoxColumn();
            colOrdTeorico = new DataGridViewTextBoxColumn();
            colOrdOk = new DataGridViewTextBoxColumn();
            grpControlBenchmark = new GroupBox();
            lblEstadoBenchmark = new Label();
            btnExportarCsv = new Button();
            btnEjecutarBenchmark = new Button();
            numConsultasBusqueda = new NumericUpDown();
            lblConsultasBusqueda = new Label();
            cmbCriterioOrden = new ComboBox();
            lblCriterioOrden = new Label();
            pnlEncabezado.SuspendLayout();
            barraEstado.SuspendLayout();
            tabPrincipal.SuspendLayout();
            tabRedLogistica.SuspendLayout();
            grpTablaFlota.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFlota).BeginInit();
            grpTablaAristas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAristas).BeginInit();
            grpTablaNodos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNodos).BeginInit();
            grpNuevoVehiculo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numVehVolumen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numVehPeso).BeginInit();
            grpNuevaArista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAristaTiempo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAristaDistancia).BeginInit();
            grpNuevoNodo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numNodoY).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNodoX).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNodoCp).BeginInit();
            tabRuteoDijkstra.SuspendLayout();
            grpTrazaDijkstra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrazaDijkstra).BeginInit();
            grpMapaRed.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbMapaGrafo).BeginInit();
            grpControlDijkstra.SuspendLayout();
            tabAsignacionCarga.SuspendLayout();
            grpEstadoVehiculosCarga.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEstadoCargaFlota).BeginInit();
            grpResultadosAsignacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultadosAsignacion).BeginInit();
            grpAccionesAsignacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvColaPendiente).BeginInit();
            grpAgregarPaqueteCola.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPaqCp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPaqAlto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPaqAncho).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPaqLargo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPaqPeso).BeginInit();
            tabBenchmarks.SuspendLayout();
            grpGraficaRendimiento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbGraficaBenchmark).BeginInit();
            grpResultadosBusqueda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenchmarkBusqueda).BeginInit();
            grpResultadosOrdenamiento.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenchmarkOrdenamiento).BeginInit();
            grpControlBenchmark.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numConsultasBusqueda).BeginInit();
            SuspendLayout();

            pnlEncabezado.BackColor = Color.White;
            pnlEncabezado.BorderStyle = BorderStyle.FixedSingle;
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1180, 56);
            pnlEncabezado.TabIndex = 0;

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitulo.ForeColor = Color.FromArgb(33, 37, 41);
            lblTitulo.Location = new Point(14, 7);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(440, 21);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Sistema de Gestion Logistica y Ruteo Dinamico de Envios";

            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitulo.ForeColor = Color.FromArgb(95, 103, 112);
            lblSubtitulo.Location = new Point(15, 31);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(520, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Integrante A - Arquitectura, TDAs Dinamicos, Grafo Ponderado, Dijkstra, Asignacion Vehicular y Benchmarks";

            barraEstado.BackColor = Color.FromArgb(242, 244, 247);
            barraEstado.Items.AddRange(new ToolStripItem[] { lblEstadoGeneral });
            barraEstado.Location = new Point(0, 698);
            barraEstado.Name = "barraEstado";
            barraEstado.Size = new Size(1180, 22);
            barraEstado.TabIndex = 1;

            lblEstadoGeneral.ForeColor = Color.FromArgb(55, 62, 70);
            lblEstadoGeneral.Name = "lblEstadoGeneral";
            lblEstadoGeneral.Size = new Size(115, 17);
            lblEstadoGeneral.Text = "Sistema inicializado.";

            tabPrincipal.Controls.Add(tabRedLogistica);
            tabPrincipal.Controls.Add(tabRuteoDijkstra);
            tabPrincipal.Controls.Add(tabAsignacionCarga);
            tabPrincipal.Controls.Add(tabBenchmarks);
            tabPrincipal.Dock = DockStyle.Fill;
            tabPrincipal.Location = new Point(0, 56);
            tabPrincipal.Name = "tabPrincipal";
            tabPrincipal.SelectedIndex = 0;
            tabPrincipal.Size = new Size(1180, 642);
            tabPrincipal.TabIndex = 2;

            tabRedLogistica.BackColor = Color.FromArgb(245, 246, 248);
            tabRedLogistica.Controls.Add(grpTablaFlota);
            tabRedLogistica.Controls.Add(grpTablaAristas);
            tabRedLogistica.Controls.Add(grpTablaNodos);
            tabRedLogistica.Controls.Add(grpNuevoVehiculo);
            tabRedLogistica.Controls.Add(grpNuevaArista);
            tabRedLogistica.Controls.Add(grpNuevoNodo);
            tabRedLogistica.Location = new Point(4, 24);
            tabRedLogistica.Name = "tabRedLogistica";
            tabRedLogistica.Padding = new Padding(3);
            tabRedLogistica.Size = new Size(1172, 614);
            tabRedLogistica.TabIndex = 0;
            tabRedLogistica.Text = "1. Red Logistica y Flota";

            grpNuevoNodo.BackColor = Color.White;
            grpNuevoNodo.Controls.Add(btnEliminarNodo);
            grpNuevoNodo.Controls.Add(btnAgregarNodo);
            grpNuevoNodo.Controls.Add(numNodoY);
            grpNuevoNodo.Controls.Add(lblNodoY);
            grpNuevoNodo.Controls.Add(numNodoX);
            grpNuevoNodo.Controls.Add(lblNodoX);
            grpNuevoNodo.Controls.Add(numNodoCp);
            grpNuevoNodo.Controls.Add(lblNodoCp);
            grpNuevoNodo.Controls.Add(cmbNodoTipo);
            grpNuevoNodo.Controls.Add(lblNodoTipo);
            grpNuevoNodo.Controls.Add(txtNodoNombre);
            grpNuevoNodo.Controls.Add(lblNodoNombre);
            grpNuevoNodo.Controls.Add(txtNodoId);
            grpNuevoNodo.Controls.Add(lblNodoId);
            grpNuevoNodo.Location = new Point(12, 10);
            grpNuevoNodo.Name = "grpNuevoNodo";
            grpNuevoNodo.Size = new Size(360, 198);
            grpNuevoNodo.TabIndex = 0;
            grpNuevoNodo.TabStop = false;
            grpNuevoNodo.Text = "Nodos de Distribucion (TDA)";

            lblNodoId.AutoSize = true;
            lblNodoId.Location = new Point(12, 26);
            lblNodoId.Name = "lblNodoId";
            lblNodoId.Size = new Size(21, 15);
            lblNodoId.Text = "ID:";

            txtNodoId.Location = new Point(76, 23);
            txtNodoId.Name = "txtNodoId";
            txtNodoId.PlaceholderText = "Ej. DOM-04";
            txtNodoId.Size = new Size(100, 23);
            txtNodoId.TabIndex = 0;

            lblNodoCp.AutoSize = true;
            lblNodoCp.Location = new Point(188, 26);
            lblNodoCp.Name = "lblNodoCp";
            lblNodoCp.Size = new Size(24, 15);
            lblNodoCp.Text = "CP:";

            numNodoCp.Location = new Point(220, 23);
            numNodoCp.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numNodoCp.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            numNodoCp.Name = "numNodoCp";
            numNodoCp.Size = new Size(124, 23);
            numNodoCp.TabIndex = 1;
            numNodoCp.Value = new decimal(new int[] { 64000, 0, 0, 0 });

            lblNodoNombre.AutoSize = true;
            lblNodoNombre.Location = new Point(12, 57);
            lblNodoNombre.Name = "lblNodoNombre";
            lblNodoNombre.Size = new Size(54, 15);
            lblNodoNombre.Text = "Nombre:";

            txtNodoNombre.Location = new Point(76, 54);
            txtNodoNombre.Name = "txtNodoNombre";
            txtNodoNombre.PlaceholderText = "Ej. Centro Monterrey";
            txtNodoNombre.Size = new Size(268, 23);
            txtNodoNombre.TabIndex = 2;

            lblNodoTipo.AutoSize = true;
            lblNodoTipo.Location = new Point(12, 88);
            lblNodoTipo.Name = "lblNodoTipo";
            lblNodoTipo.Size = new Size(33, 15);
            lblNodoTipo.Text = "Tipo:";

            cmbNodoTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNodoTipo.Location = new Point(76, 85);
            cmbNodoTipo.Name = "cmbNodoTipo";
            cmbNodoTipo.Size = new Size(268, 23);
            cmbNodoTipo.TabIndex = 3;

            lblNodoX.AutoSize = true;
            lblNodoX.Location = new Point(12, 119);
            lblNodoX.Name = "lblNodoX";
            lblNodoX.Size = new Size(49, 15);
            lblNodoX.Text = "Pos X %:";

            numNodoX.Location = new Point(76, 116);
            numNodoX.Maximum = new decimal(new int[] { 95, 0, 0, 0 });
            numNodoX.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numNodoX.Name = "numNodoX";
            numNodoX.Size = new Size(95, 23);
            numNodoX.TabIndex = 4;
            numNodoX.Value = new decimal(new int[] { 50, 0, 0, 0 });

            lblNodoY.AutoSize = true;
            lblNodoY.Location = new Point(188, 119);
            lblNodoY.Name = "lblNodoY";
            lblNodoY.Size = new Size(49, 15);
            lblNodoY.Text = "Pos Y %:";

            numNodoY.Location = new Point(249, 116);
            numNodoY.Maximum = new decimal(new int[] { 95, 0, 0, 0 });
            numNodoY.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numNodoY.Name = "numNodoY";
            numNodoY.Size = new Size(95, 23);
            numNodoY.TabIndex = 5;
            numNodoY.Value = new decimal(new int[] { 50, 0, 0, 0 });

            btnAgregarNodo.BackColor = Color.FromArgb(52, 73, 94);
            btnAgregarNodo.FlatStyle = FlatStyle.Flat;
            btnAgregarNodo.ForeColor = Color.White;
            btnAgregarNodo.Location = new Point(12, 152);
            btnAgregarNodo.Name = "btnAgregarNodo";
            btnAgregarNodo.Size = new Size(160, 32);
            btnAgregarNodo.TabIndex = 6;
            btnAgregarNodo.Text = "Agregar Nodo";
            btnAgregarNodo.UseVisualStyleBackColor = false;
            btnAgregarNodo.Click += btnAgregarNodo_Click;

            btnEliminarNodo.BackColor = Color.FromArgb(240, 242, 245);
            btnEliminarNodo.FlatStyle = FlatStyle.Flat;
            btnEliminarNodo.ForeColor = Color.FromArgb(33, 37, 41);
            btnEliminarNodo.Location = new Point(184, 152);
            btnEliminarNodo.Name = "btnEliminarNodo";
            btnEliminarNodo.Size = new Size(160, 32);
            btnEliminarNodo.TabIndex = 7;
            btnEliminarNodo.Text = "Eliminar Seleccionado";
            btnEliminarNodo.UseVisualStyleBackColor = false;
            btnEliminarNodo.Click += btnEliminarNodo_Click;

            grpNuevaArista.BackColor = Color.White;
            grpNuevaArista.Controls.Add(btnEliminarArista);
            grpNuevaArista.Controls.Add(btnAgregarArista);
            grpNuevaArista.Controls.Add(chkAristaBidireccional);
            grpNuevaArista.Controls.Add(numAristaTiempo);
            grpNuevaArista.Controls.Add(lblAristaTiempo);
            grpNuevaArista.Controls.Add(numAristaDistancia);
            grpNuevaArista.Controls.Add(lblAristaDistancia);
            grpNuevaArista.Controls.Add(cmbAristaDestino);
            grpNuevaArista.Controls.Add(lblAristaDestino);
            grpNuevaArista.Controls.Add(cmbAristaOrigen);
            grpNuevaArista.Controls.Add(lblAristaOrigen);
            grpNuevaArista.Location = new Point(12, 214);
            grpNuevaArista.Name = "grpNuevaArista";
            grpNuevaArista.Size = new Size(360, 194);
            grpNuevaArista.TabIndex = 1;
            grpNuevaArista.TabStop = false;
            grpNuevaArista.Text = "Conexiones Viales (Aristas Ponderadas)";

            lblAristaOrigen.AutoSize = true;
            lblAristaOrigen.Location = new Point(12, 27);
            lblAristaOrigen.Name = "lblAristaOrigen";
            lblAristaOrigen.Size = new Size(46, 15);
            lblAristaOrigen.Text = "Origen:";

            cmbAristaOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAristaOrigen.Location = new Point(76, 24);
            cmbAristaOrigen.Name = "cmbAristaOrigen";
            cmbAristaOrigen.Size = new Size(268, 23);
            cmbAristaOrigen.TabIndex = 0;

            lblAristaDestino.AutoSize = true;
            lblAristaDestino.Location = new Point(12, 58);
            lblAristaDestino.Name = "lblAristaDestino";
            lblAristaDestino.Size = new Size(50, 15);
            lblAristaDestino.Text = "Destino:";

            cmbAristaDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAristaDestino.Location = new Point(76, 55);
            cmbAristaDestino.Name = "cmbAristaDestino";
            cmbAristaDestino.Size = new Size(268, 23);
            cmbAristaDestino.TabIndex = 1;

            lblAristaDistancia.AutoSize = true;
            lblAristaDistancia.Location = new Point(12, 89);
            lblAristaDistancia.Name = "lblAristaDistancia";
            lblAristaDistancia.Size = new Size(60, 15);
            lblAristaDistancia.Text = "Dist. (km):";

            numAristaDistancia.DecimalPlaces = 1;
            numAristaDistancia.Location = new Point(76, 86);
            numAristaDistancia.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numAristaDistancia.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAristaDistancia.Name = "numAristaDistancia";
            numAristaDistancia.Size = new Size(95, 23);
            numAristaDistancia.TabIndex = 2;
            numAristaDistancia.Value = new decimal(new int[] { 120, 0, 0, 0 });

            lblAristaTiempo.AutoSize = true;
            lblAristaTiempo.Location = new Point(182, 89);
            lblAristaTiempo.Name = "lblAristaTiempo";
            lblAristaTiempo.Size = new Size(65, 15);
            lblAristaTiempo.Text = "Minutos:";

            numAristaTiempo.DecimalPlaces = 1;
            numAristaTiempo.Location = new Point(249, 86);
            numAristaTiempo.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numAristaTiempo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAristaTiempo.Name = "numAristaTiempo";
            numAristaTiempo.Size = new Size(95, 23);
            numAristaTiempo.TabIndex = 3;
            numAristaTiempo.Value = new decimal(new int[] { 110, 0, 0, 0 });

            chkAristaBidireccional.AutoSize = true;
            chkAristaBidireccional.Checked = true;
            chkAristaBidireccional.CheckState = CheckState.Checked;
            chkAristaBidireccional.Location = new Point(12, 118);
            chkAristaBidireccional.Name = "chkAristaBidireccional";
            chkAristaBidireccional.Size = new Size(156, 19);
            chkAristaBidireccional.TabIndex = 4;
            chkAristaBidireccional.Text = "Conexion bidireccional";

            btnAgregarArista.BackColor = Color.FromArgb(52, 73, 94);
            btnAgregarArista.FlatStyle = FlatStyle.Flat;
            btnAgregarArista.ForeColor = Color.White;
            btnAgregarArista.Location = new Point(12, 148);
            btnAgregarArista.Name = "btnAgregarArista";
            btnAgregarArista.Size = new Size(160, 32);
            btnAgregarArista.TabIndex = 5;
            btnAgregarArista.Text = "Agregar Arista";
            btnAgregarArista.UseVisualStyleBackColor = false;
            btnAgregarArista.Click += btnAgregarArista_Click;

            btnEliminarArista.BackColor = Color.FromArgb(240, 242, 245);
            btnEliminarArista.FlatStyle = FlatStyle.Flat;
            btnEliminarArista.ForeColor = Color.FromArgb(33, 37, 41);
            btnEliminarArista.Location = new Point(184, 148);
            btnEliminarArista.Name = "btnEliminarArista";
            btnEliminarArista.Size = new Size(160, 32);
            btnEliminarArista.TabIndex = 6;
            btnEliminarArista.Text = "Eliminar Arista";
            btnEliminarArista.UseVisualStyleBackColor = false;
            btnEliminarArista.Click += btnEliminarArista_Click;

            grpNuevoVehiculo.BackColor = Color.White;
            grpNuevoVehiculo.Controls.Add(btnRestaurarEscenario);
            grpNuevoVehiculo.Controls.Add(btnAgregarVehiculo);
            grpNuevoVehiculo.Controls.Add(numVehVolumen);
            grpNuevoVehiculo.Controls.Add(lblVehVolumen);
            grpNuevoVehiculo.Controls.Add(numVehPeso);
            grpNuevoVehiculo.Controls.Add(lblVehPeso);
            grpNuevoVehiculo.Controls.Add(txtVehPlaca);
            grpNuevoVehiculo.Controls.Add(lblVehPlaca);
            grpNuevoVehiculo.Controls.Add(txtVehModelo);
            grpNuevoVehiculo.Controls.Add(lblVehModelo);
            grpNuevoVehiculo.Controls.Add(txtVehId);
            grpNuevoVehiculo.Controls.Add(lblVehId);
            grpNuevoVehiculo.Location = new Point(12, 414);
            grpNuevoVehiculo.Name = "grpNuevoVehiculo";
            grpNuevoVehiculo.Size = new Size(360, 188);
            grpNuevoVehiculo.TabIndex = 2;
            grpNuevoVehiculo.TabStop = false;
            grpNuevoVehiculo.Text = "Flota Vehicular (Lista Dinamica)";

            lblVehId.AutoSize = true;
            lblVehId.Location = new Point(12, 26);
            lblVehId.Name = "lblVehId";
            lblVehId.Size = new Size(21, 15);
            lblVehId.Text = "ID:";

            txtVehId.Location = new Point(76, 23);
            txtVehId.Name = "txtVehId";
            txtVehId.PlaceholderText = "Ej. VEH-04";
            txtVehId.Size = new Size(100, 23);
            txtVehId.TabIndex = 0;

            lblVehPlaca.AutoSize = true;
            lblVehPlaca.Location = new Point(186, 26);
            lblVehPlaca.Name = "lblVehPlaca";
            lblVehPlaca.Size = new Size(38, 15);
            lblVehPlaca.Text = "Placa:";

            txtVehPlaca.Location = new Point(234, 23);
            txtVehPlaca.Name = "txtVehPlaca";
            txtVehPlaca.PlaceholderText = "MX-704-D";
            txtVehPlaca.Size = new Size(110, 23);
            txtVehPlaca.TabIndex = 1;

            lblVehModelo.AutoSize = true;
            lblVehModelo.Location = new Point(12, 58);
            lblVehModelo.Name = "lblVehModelo";
            lblVehModelo.Size = new Size(51, 15);
            lblVehModelo.Text = "Modelo:";

            txtVehModelo.Location = new Point(76, 55);
            txtVehModelo.Name = "txtVehModelo";
            txtVehModelo.PlaceholderText = "Ej. Kenworth T370";
            txtVehModelo.Size = new Size(268, 23);
            txtVehModelo.TabIndex = 2;

            lblVehPeso.AutoSize = true;
            lblVehPeso.Location = new Point(12, 91);
            lblVehPeso.Name = "lblVehPeso";
            lblVehPeso.Size = new Size(60, 15);
            lblVehPeso.Text = "Peso (kg):";

            numVehPeso.Location = new Point(76, 88);
            numVehPeso.Maximum = new decimal(new int[] { 25000, 0, 0, 0 });
            numVehPeso.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            numVehPeso.Name = "numVehPeso";
            numVehPeso.Size = new Size(95, 23);
            numVehPeso.TabIndex = 3;
            numVehPeso.Value = new decimal(new int[] { 1200, 0, 0, 0 });

            lblVehVolumen.AutoSize = true;
            lblVehVolumen.Location = new Point(182, 91);
            lblVehVolumen.Name = "lblVehVolumen";
            lblVehVolumen.Size = new Size(63, 15);
            lblVehVolumen.Text = "Vol. (m3):";

            numVehVolumen.DecimalPlaces = 1;
            numVehVolumen.Location = new Point(249, 88);
            numVehVolumen.Maximum = new decimal(new int[] { 150, 0, 0, 0 });
            numVehVolumen.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numVehVolumen.Name = "numVehVolumen";
            numVehVolumen.Size = new Size(95, 23);
            numVehVolumen.TabIndex = 4;
            numVehVolumen.Value = new decimal(new int[] { 18, 0, 0, 0 });

            btnAgregarVehiculo.BackColor = Color.FromArgb(52, 73, 94);
            btnAgregarVehiculo.FlatStyle = FlatStyle.Flat;
            btnAgregarVehiculo.ForeColor = Color.White;
            btnAgregarVehiculo.Location = new Point(12, 134);
            btnAgregarVehiculo.Name = "btnAgregarVehiculo";
            btnAgregarVehiculo.Size = new Size(160, 32);
            btnAgregarVehiculo.TabIndex = 5;
            btnAgregarVehiculo.Text = "Registrar Vehiculo";
            btnAgregarVehiculo.UseVisualStyleBackColor = false;
            btnAgregarVehiculo.Click += btnAgregarVehiculo_Click;

            btnRestaurarEscenario.BackColor = Color.FromArgb(240, 242, 245);
            btnRestaurarEscenario.FlatStyle = FlatStyle.Flat;
            btnRestaurarEscenario.ForeColor = Color.FromArgb(33, 37, 41);
            btnRestaurarEscenario.Location = new Point(184, 134);
            btnRestaurarEscenario.Name = "btnRestaurarEscenario";
            btnRestaurarEscenario.Size = new Size(160, 32);
            btnRestaurarEscenario.TabIndex = 6;
            btnRestaurarEscenario.Text = "Restaurar Red Base";
            btnRestaurarEscenario.UseVisualStyleBackColor = false;
            btnRestaurarEscenario.Click += btnRestaurarEscenario_Click;

            grpTablaNodos.BackColor = Color.White;
            grpTablaNodos.Controls.Add(dgvNodos);
            grpTablaNodos.Location = new Point(384, 10);
            grpTablaNodos.Name = "grpTablaNodos";
            grpTablaNodos.Size = new Size(774, 198);
            grpTablaNodos.TabIndex = 3;
            grpTablaNodos.TabStop = false;
            grpTablaNodos.Text = "Nodos Registrados en el Grafo";

            dgvNodos.AllowUserToAddRows = false;
            dgvNodos.AllowUserToDeleteRows = false;
            dgvNodos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNodos.BackgroundColor = Color.White;
            dgvNodos.BorderStyle = BorderStyle.None;
            dgvNodos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNodos.Columns.AddRange(new DataGridViewColumn[] { colNodoId, colNodoNombre, colNodoTipo, colNodoCp });
            dgvNodos.Dock = DockStyle.Fill;
            dgvNodos.Location = new Point(3, 19);
            dgvNodos.MultiSelect = false;
            dgvNodos.Name = "dgvNodos";
            dgvNodos.ReadOnly = true;
            dgvNodos.RowHeadersVisible = false;
            dgvNodos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNodos.Size = new Size(768, 176);
            dgvNodos.TabIndex = 0;

            colNodoId.FillWeight = 18F;
            colNodoId.HeaderText = "ID";
            colNodoId.Name = "colNodoId";
            colNodoId.ReadOnly = true;

            colNodoNombre.FillWeight = 42F;
            colNodoNombre.HeaderText = "Nombre";
            colNodoNombre.Name = "colNodoNombre";
            colNodoNombre.ReadOnly = true;

            colNodoTipo.FillWeight = 25F;
            colNodoTipo.HeaderText = "Tipo";
            colNodoTipo.Name = "colNodoTipo";
            colNodoTipo.ReadOnly = true;

            colNodoCp.FillWeight = 15F;
            colNodoCp.HeaderText = "C.P.";
            colNodoCp.Name = "colNodoCp";
            colNodoCp.ReadOnly = true;

            grpTablaAristas.BackColor = Color.White;
            grpTablaAristas.Controls.Add(dgvAristas);
            grpTablaAristas.Location = new Point(384, 214);
            grpTablaAristas.Name = "grpTablaAristas";
            grpTablaAristas.Size = new Size(774, 194);
            grpTablaAristas.TabIndex = 4;
            grpTablaAristas.TabStop = false;
            grpTablaAristas.Text = "Listas de Adyacencia (Aristas Viales)";

            dgvAristas.AllowUserToAddRows = false;
            dgvAristas.AllowUserToDeleteRows = false;
            dgvAristas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAristas.BackgroundColor = Color.White;
            dgvAristas.BorderStyle = BorderStyle.None;
            dgvAristas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAristas.Columns.AddRange(new DataGridViewColumn[] { colAriOrigen, colAriDestino, colAriDistancia, colAriTiempo, colAriPeaje });
            dgvAristas.Dock = DockStyle.Fill;
            dgvAristas.Location = new Point(3, 19);
            dgvAristas.MultiSelect = false;
            dgvAristas.Name = "dgvAristas";
            dgvAristas.ReadOnly = true;
            dgvAristas.RowHeadersVisible = false;
            dgvAristas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAristas.Size = new Size(768, 172);
            dgvAristas.TabIndex = 0;

            colAriOrigen.HeaderText = "Origen";
            colAriOrigen.Name = "colAriOrigen";
            colAriOrigen.ReadOnly = true;

            colAriDestino.HeaderText = "Destino";
            colAriDestino.Name = "colAriDestino";
            colAriDestino.ReadOnly = true;

            colAriDistancia.HeaderText = "Distancia (km)";
            colAriDistancia.Name = "colAriDistancia";
            colAriDistancia.ReadOnly = true;

            colAriTiempo.HeaderText = "Tiempo (min)";
            colAriTiempo.Name = "colAriTiempo";
            colAriTiempo.ReadOnly = true;

            colAriPeaje.HeaderText = "Peaje (MXN)";
            colAriPeaje.Name = "colAriPeaje";
            colAriPeaje.ReadOnly = true;

            grpTablaFlota.BackColor = Color.White;
            grpTablaFlota.Controls.Add(dgvFlota);
            grpTablaFlota.Location = new Point(384, 414);
            grpTablaFlota.Name = "grpTablaFlota";
            grpTablaFlota.Size = new Size(774, 188);
            grpTablaFlota.TabIndex = 5;
            grpTablaFlota.TabStop = false;
            grpTablaFlota.Text = "Unidades de Flota Vehicular";

            dgvFlota.AllowUserToAddRows = false;
            dgvFlota.AllowUserToDeleteRows = false;
            dgvFlota.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFlota.BackgroundColor = Color.White;
            dgvFlota.BorderStyle = BorderStyle.None;
            dgvFlota.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFlota.Columns.AddRange(new DataGridViewColumn[] { colFlotaId, colFlotaModelo, colFlotaPlaca, colFlotaCapPeso, colFlotaCargaActual, colFlotaUso, colFlotaPaquetes });
            dgvFlota.Dock = DockStyle.Fill;
            dgvFlota.Location = new Point(3, 19);
            dgvFlota.MultiSelect = false;
            dgvFlota.Name = "dgvFlota";
            dgvFlota.ReadOnly = true;
            dgvFlota.RowHeadersVisible = false;
            dgvFlota.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFlota.Size = new Size(768, 166);
            dgvFlota.TabIndex = 0;

            colFlotaId.HeaderText = "ID";
            colFlotaId.Name = "colFlotaId";
            colFlotaId.ReadOnly = true;

            colFlotaModelo.HeaderText = "Modelo";
            colFlotaModelo.Name = "colFlotaModelo";
            colFlotaModelo.ReadOnly = true;

            colFlotaPlaca.HeaderText = "Placa";
            colFlotaPlaca.Name = "colFlotaPlaca";
            colFlotaPlaca.ReadOnly = true;

            colFlotaCapPeso.HeaderText = "Cap. Peso (kg)";
            colFlotaCapPeso.Name = "colFlotaCapPeso";
            colFlotaCapPeso.ReadOnly = true;

            colFlotaCargaActual.HeaderText = "Carga (kg)";
            colFlotaCargaActual.Name = "colFlotaCargaActual";
            colFlotaCargaActual.ReadOnly = true;

            colFlotaUso.HeaderText = "Uso %";
            colFlotaUso.Name = "colFlotaUso";
            colFlotaUso.ReadOnly = true;

            colFlotaPaquetes.HeaderText = "Paquetes";
            colFlotaPaquetes.Name = "colFlotaPaquetes";
            colFlotaPaquetes.ReadOnly = true;

            tabRuteoDijkstra.BackColor = Color.FromArgb(245, 246, 248);
            tabRuteoDijkstra.Controls.Add(grpTrazaDijkstra);
            tabRuteoDijkstra.Controls.Add(grpMapaRed);
            tabRuteoDijkstra.Controls.Add(grpControlDijkstra);
            tabRuteoDijkstra.Location = new Point(4, 24);
            tabRuteoDijkstra.Name = "tabRuteoDijkstra";
            tabRuteoDijkstra.Padding = new Padding(3);
            tabRuteoDijkstra.Size = new Size(1172, 614);
            tabRuteoDijkstra.TabIndex = 1;
            tabRuteoDijkstra.Text = "2. Ruteo Optimo (Dijkstra)";

            grpControlDijkstra.BackColor = Color.White;
            grpControlDijkstra.Controls.Add(lblResumenRuta);
            grpControlDijkstra.Controls.Add(btnProbarNodoAislado);
            grpControlDijkstra.Controls.Add(btnCalcularRuta);
            grpControlDijkstra.Controls.Add(cmbRutaDestino);
            grpControlDijkstra.Controls.Add(lblRutaDestino);
            grpControlDijkstra.Controls.Add(cmbRutaOrigen);
            grpControlDijkstra.Controls.Add(lblRutaOrigen);
            grpControlDijkstra.Location = new Point(12, 10);
            grpControlDijkstra.Name = "grpControlDijkstra";
            grpControlDijkstra.Size = new Size(1146, 80);
            grpControlDijkstra.TabIndex = 0;
            grpControlDijkstra.TabStop = false;
            grpControlDijkstra.Text = "Calculo de Camino Minimo con Algoritmo de Dijkstra";

            lblRutaOrigen.AutoSize = true;
            lblRutaOrigen.Location = new Point(14, 26);
            lblRutaOrigen.Name = "lblRutaOrigen";
            lblRutaOrigen.Size = new Size(46, 15);
            lblRutaOrigen.Text = "Origen:";

            cmbRutaOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRutaOrigen.Location = new Point(66, 23);
            cmbRutaOrigen.Name = "cmbRutaOrigen";
            cmbRutaOrigen.Size = new Size(195, 23);
            cmbRutaOrigen.TabIndex = 0;

            lblRutaDestino.AutoSize = true;
            lblRutaDestino.Location = new Point(275, 26);
            lblRutaDestino.Name = "lblRutaDestino";
            lblRutaDestino.Size = new Size(50, 15);
            lblRutaDestino.Text = "Destino:";

            cmbRutaDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRutaDestino.Location = new Point(332, 23);
            cmbRutaDestino.Name = "cmbRutaDestino";
            cmbRutaDestino.Size = new Size(195, 23);
            cmbRutaDestino.TabIndex = 1;

            btnCalcularRuta.BackColor = Color.FromArgb(52, 73, 94);
            btnCalcularRuta.FlatStyle = FlatStyle.Flat;
            btnCalcularRuta.ForeColor = Color.White;
            btnCalcularRuta.Location = new Point(544, 19);
            btnCalcularRuta.Name = "btnCalcularRuta";
            btnCalcularRuta.Size = new Size(170, 30);
            btnCalcularRuta.TabIndex = 2;
            btnCalcularRuta.Text = "Calcular Ruta Optima";
            btnCalcularRuta.UseVisualStyleBackColor = false;
            btnCalcularRuta.Click += btnCalcularRuta_Click;

            btnProbarNodoAislado.BackColor = Color.FromArgb(240, 242, 245);
            btnProbarNodoAislado.FlatStyle = FlatStyle.Flat;
            btnProbarNodoAislado.ForeColor = Color.FromArgb(33, 37, 41);
            btnProbarNodoAislado.Location = new Point(726, 19);
            btnProbarNodoAislado.Name = "btnProbarNodoAislado";
            btnProbarNodoAislado.Size = new Size(185, 30);
            btnProbarNodoAislado.TabIndex = 3;
            btnProbarNodoAislado.Text = "Agregar Nodo No Conexo";
            btnProbarNodoAislado.UseVisualStyleBackColor = false;
            btnProbarNodoAislado.Click += btnProbarNodoAislado_Click;

            lblResumenRuta.AutoSize = true;
            lblResumenRuta.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblResumenRuta.ForeColor = Color.FromArgb(44, 62, 80);
            lblResumenRuta.Location = new Point(14, 54);
            lblResumenRuta.Name = "lblResumenRuta";
            lblResumenRuta.Size = new Size(340, 15);
            lblResumenRuta.Text = "Seleccione origen y destino y presione Calcular Ruta Optima.";

            grpMapaRed.BackColor = Color.White;
            grpMapaRed.Controls.Add(pbMapaGrafo);
            grpMapaRed.Location = new Point(12, 98);
            grpMapaRed.Name = "grpMapaRed";
            grpMapaRed.Size = new Size(610, 504);
            grpMapaRed.TabIndex = 1;
            grpMapaRed.TabStop = false;
            grpMapaRed.Text = "Topologia del Grafo Ponderado y Ruta Resaltada";

            pbMapaGrafo.BackColor = Color.White;
            pbMapaGrafo.Dock = DockStyle.Fill;
            pbMapaGrafo.Location = new Point(3, 19);
            pbMapaGrafo.Name = "pbMapaGrafo";
            pbMapaGrafo.Size = new Size(604, 482);
            pbMapaGrafo.TabIndex = 0;
            pbMapaGrafo.TabStop = false;
            pbMapaGrafo.Paint += pbMapaGrafo_Paint;

            grpTrazaDijkstra.BackColor = Color.White;
            grpTrazaDijkstra.Controls.Add(dgvTrazaDijkstra);
            grpTrazaDijkstra.Location = new Point(632, 98);
            grpTrazaDijkstra.Name = "grpTrazaDijkstra";
            grpTrazaDijkstra.Size = new Size(526, 504);
            grpTrazaDijkstra.TabIndex = 2;
            grpTrazaDijkstra.TabStop = false;
            grpTrazaDijkstra.Text = "Traza Tabular de Ejecucion de Dijkstra";

            dgvTrazaDijkstra.AllowUserToAddRows = false;
            dgvTrazaDijkstra.AllowUserToDeleteRows = false;
            dgvTrazaDijkstra.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTrazaDijkstra.BackgroundColor = Color.White;
            dgvTrazaDijkstra.BorderStyle = BorderStyle.None;
            dgvTrazaDijkstra.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTrazaDijkstra.Columns.AddRange(new DataGridViewColumn[] { colTrazaIter, colTrazaNodo, colTrazaDist, colTrazaRelaj, colTrazaVector });
            dgvTrazaDijkstra.Dock = DockStyle.Fill;
            dgvTrazaDijkstra.Location = new Point(3, 19);
            dgvTrazaDijkstra.Name = "dgvTrazaDijkstra";
            dgvTrazaDijkstra.ReadOnly = true;
            dgvTrazaDijkstra.RowHeadersVisible = false;
            dgvTrazaDijkstra.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTrazaDijkstra.Size = new Size(520, 482);
            dgvTrazaDijkstra.TabIndex = 0;

            colTrazaIter.FillWeight = 10F;
            colTrazaIter.HeaderText = "#";
            colTrazaIter.Name = "colTrazaIter";
            colTrazaIter.ReadOnly = true;

            colTrazaNodo.FillWeight = 16F;
            colTrazaNodo.HeaderText = "Nodo";
            colTrazaNodo.Name = "colTrazaNodo";
            colTrazaNodo.ReadOnly = true;

            colTrazaDist.FillWeight = 15F;
            colTrazaDist.HeaderText = "Dist. km";
            colTrazaDist.Name = "colTrazaDist";
            colTrazaDist.ReadOnly = true;

            colTrazaRelaj.FillWeight = 29F;
            colTrazaRelaj.HeaderText = "Relajaciones";
            colTrazaRelaj.Name = "colTrazaRelaj";
            colTrazaRelaj.ReadOnly = true;

            colTrazaVector.FillWeight = 30F;
            colTrazaVector.HeaderText = "Vector Distancias";
            colTrazaVector.Name = "colTrazaVector";
            colTrazaVector.ReadOnly = true;

            tabAsignacionCarga.BackColor = Color.FromArgb(245, 246, 248);
            tabAsignacionCarga.Controls.Add(grpEstadoVehiculosCarga);
            tabAsignacionCarga.Controls.Add(grpResultadosAsignacion);
            tabAsignacionCarga.Controls.Add(grpAccionesAsignacion);
            tabAsignacionCarga.Controls.Add(grpAgregarPaqueteCola);
            tabAsignacionCarga.Location = new Point(4, 24);
            tabAsignacionCarga.Name = "tabAsignacionCarga";
            tabAsignacionCarga.Padding = new Padding(3);
            tabAsignacionCarga.Size = new Size(1172, 614);
            tabAsignacionCarga.TabIndex = 2;
            tabAsignacionCarga.Text = "3. Asignacion de Carga";

            grpAgregarPaqueteCola.BackColor = Color.White;
            grpAgregarPaqueteCola.Controls.Add(lblPreviewVolumetrico);
            grpAgregarPaqueteCola.Controls.Add(btnCargarLoteDemo);
            grpAgregarPaqueteCola.Controls.Add(btnEncolarPaquete);
            grpAgregarPaqueteCola.Controls.Add(cmbPaqDestino);
            grpAgregarPaqueteCola.Controls.Add(lblPaqDestino);
            grpAgregarPaqueteCola.Controls.Add(cmbPaqUrgencia);
            grpAgregarPaqueteCola.Controls.Add(lblPaqUrgencia);
            grpAgregarPaqueteCola.Controls.Add(numPaqCp);
            grpAgregarPaqueteCola.Controls.Add(lblPaqCp);
            grpAgregarPaqueteCola.Controls.Add(numPaqAlto);
            grpAgregarPaqueteCola.Controls.Add(numPaqAncho);
            grpAgregarPaqueteCola.Controls.Add(numPaqLargo);
            grpAgregarPaqueteCola.Controls.Add(lblPaqDimensiones);
            grpAgregarPaqueteCola.Controls.Add(numPaqPeso);
            grpAgregarPaqueteCola.Controls.Add(lblPaqPeso);
            grpAgregarPaqueteCola.Controls.Add(txtPaqGuia);
            grpAgregarPaqueteCola.Controls.Add(lblPaqGuia);
            grpAgregarPaqueteCola.Location = new Point(12, 10);
            grpAgregarPaqueteCola.Name = "grpAgregarPaqueteCola";
            grpAgregarPaqueteCola.Size = new Size(346, 272);
            grpAgregarPaqueteCola.TabIndex = 0;
            grpAgregarPaqueteCola.TabStop = false;
            grpAgregarPaqueteCola.Text = "Entrada de Paquetes (Cajas y Peso Volumetrico)";

            lblPaqGuia.AutoSize = true;
            lblPaqGuia.Location = new Point(12, 26);
            lblPaqGuia.Name = "lblPaqGuia";
            lblPaqGuia.Size = new Size(34, 15);
            lblPaqGuia.Text = "Guia:";

            txtPaqGuia.Location = new Point(84, 23);
            txtPaqGuia.Name = "txtPaqGuia";
            txtPaqGuia.PlaceholderText = "Ej. ENV-2001";
            txtPaqGuia.Size = new Size(246, 23);
            txtPaqGuia.TabIndex = 0;

            lblPaqPeso.AutoSize = true;
            lblPaqPeso.Location = new Point(12, 57);
            lblPaqPeso.Name = "lblPaqPeso";
            lblPaqPeso.Size = new Size(60, 15);
            lblPaqPeso.Text = "Peso (kg):";

            numPaqPeso.DecimalPlaces = 1;
            numPaqPeso.Location = new Point(84, 54);
            numPaqPeso.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numPaqPeso.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPaqPeso.Name = "numPaqPeso";
            numPaqPeso.Size = new Size(88, 23);
            numPaqPeso.TabIndex = 1;
            numPaqPeso.Value = new decimal(new int[] { 150, 0, 0, 0 });
            numPaqPeso.ValueChanged += PaqueteParametros_Changed;

            lblPaqCp.AutoSize = true;
            lblPaqCp.Location = new Point(182, 57);
            lblPaqCp.Name = "lblPaqCp";
            lblPaqCp.Size = new Size(32, 15);
            lblPaqCp.Text = "C.P.:";

            numPaqCp.Location = new Point(220, 54);
            numPaqCp.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numPaqCp.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            numPaqCp.Name = "numPaqCp";
            numPaqCp.Size = new Size(110, 23);
            numPaqCp.TabIndex = 2;
            numPaqCp.Value = new decimal(new int[] { 44100, 0, 0, 0 });

            lblPaqDimensiones.AutoSize = true;
            lblPaqDimensiones.Location = new Point(12, 88);
            lblPaqDimensiones.Name = "lblPaqDimensiones";
            lblPaqDimensiones.Size = new Size(68, 15);
            lblPaqDimensiones.Text = "L×A×H cm:";

            numPaqLargo.Location = new Point(84, 85);
            numPaqLargo.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            numPaqLargo.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numPaqLargo.Name = "numPaqLargo";
            numPaqLargo.Size = new Size(76, 23);
            numPaqLargo.TabIndex = 3;
            numPaqLargo.Value = new decimal(new int[] { 80, 0, 0, 0 });
            numPaqLargo.ValueChanged += PaqueteParametros_Changed;

            numPaqAncho.Location = new Point(168, 85);
            numPaqAncho.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            numPaqAncho.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numPaqAncho.Name = "numPaqAncho";
            numPaqAncho.Size = new Size(76, 23);
            numPaqAncho.TabIndex = 4;
            numPaqAncho.Value = new decimal(new int[] { 60, 0, 0, 0 });
            numPaqAncho.ValueChanged += PaqueteParametros_Changed;

            numPaqAlto.Location = new Point(252, 85);
            numPaqAlto.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            numPaqAlto.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numPaqAlto.Name = "numPaqAlto";
            numPaqAlto.Size = new Size(78, 23);
            numPaqAlto.TabIndex = 5;
            numPaqAlto.Value = new decimal(new int[] { 60, 0, 0, 0 });
            numPaqAlto.ValueChanged += PaqueteParametros_Changed;

            lblPaqUrgencia.AutoSize = true;
            lblPaqUrgencia.Location = new Point(12, 119);
            lblPaqUrgencia.Name = "lblPaqUrgencia";
            lblPaqUrgencia.Size = new Size(57, 15);
            lblPaqUrgencia.Text = "Urgencia:";

            cmbPaqUrgencia.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaqUrgencia.Location = new Point(84, 116);
            cmbPaqUrgencia.Name = "cmbPaqUrgencia";
            cmbPaqUrgencia.Size = new Size(106, 23);
            cmbPaqUrgencia.TabIndex = 6;
            cmbPaqUrgencia.SelectedIndexChanged += PaqueteParametros_Changed;

            lblPaqDestino.AutoSize = true;
            lblPaqDestino.Location = new Point(198, 119);
            lblPaqDestino.Name = "lblPaqDestino";
            lblPaqDestino.Size = new Size(36, 15);
            lblPaqDestino.Text = "Dest:";

            cmbPaqDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaqDestino.Location = new Point(238, 116);
            cmbPaqDestino.Name = "cmbPaqDestino";
            cmbPaqDestino.Size = new Size(92, 23);
            cmbPaqDestino.TabIndex = 7;

            lblPreviewVolumetrico.BackColor = Color.FromArgb(245, 246, 248);
            lblPreviewVolumetrico.BorderStyle = BorderStyle.FixedSingle;
            lblPreviewVolumetrico.ForeColor = Color.FromArgb(44, 62, 80);
            lblPreviewVolumetrico.Location = new Point(12, 148);
            lblPreviewVolumetrico.Name = "lblPreviewVolumetrico";
            lblPreviewVolumetrico.Padding = new Padding(4, 3, 4, 3);
            lblPreviewVolumetrico.Size = new Size(318, 44);
            lblPreviewVolumetrico.Text = "Vol: 0.288 m3 | P.Vol: 57.6 kg\r\nCobro: Peso Real (150.0 kg) | Costo: $4,050.00";

            btnEncolarPaquete.BackColor = Color.FromArgb(52, 73, 94);
            btnEncolarPaquete.FlatStyle = FlatStyle.Flat;
            btnEncolarPaquete.ForeColor = Color.White;
            btnEncolarPaquete.Location = new Point(12, 224);
            btnEncolarPaquete.Name = "btnEncolarPaquete";
            btnEncolarPaquete.Size = new Size(155, 34);
            btnEncolarPaquete.TabIndex = 8;
            btnEncolarPaquete.Text = "Agregar a Cola";
            btnEncolarPaquete.UseVisualStyleBackColor = false;
            btnEncolarPaquete.Click += btnEncolarPaquete_Click;

            btnCargarLoteDemo.BackColor = Color.FromArgb(240, 242, 245);
            btnCargarLoteDemo.FlatStyle = FlatStyle.Flat;
            btnCargarLoteDemo.ForeColor = Color.FromArgb(33, 37, 41);
            btnCargarLoteDemo.Location = new Point(175, 224);
            btnCargarLoteDemo.Name = "btnCargarLoteDemo";
            btnCargarLoteDemo.Size = new Size(155, 34);
            btnCargarLoteDemo.TabIndex = 9;
            btnCargarLoteDemo.Text = "Cargar Lote Demo";
            btnCargarLoteDemo.UseVisualStyleBackColor = false;
            btnCargarLoteDemo.Click += btnCargarLoteDemo_Click;

            grpAccionesAsignacion.BackColor = Color.White;
            grpAccionesAsignacion.Controls.Add(btnPlanificarViajes);
            grpAccionesAsignacion.Controls.Add(btnHistorialAuditoria);
            grpAccionesAsignacion.Controls.Add(dgvColaPendiente);
            grpAccionesAsignacion.Controls.Add(btnDescargarFlota);
            grpAccionesAsignacion.Controls.Add(btnProcesarCola);
            grpAccionesAsignacion.Controls.Add(lblInfoIntegracion);
            grpAccionesAsignacion.Location = new Point(12, 288);
            grpAccionesAsignacion.Name = "grpAccionesAsignacion";
            grpAccionesAsignacion.Size = new Size(346, 314);
            grpAccionesAsignacion.TabIndex = 1;
            grpAccionesAsignacion.TabStop = false;
            grpAccionesAsignacion.Text = "Cola de Entrada y Despacho a Vehiculos";

            lblInfoIntegracion.ForeColor = Color.FromArgb(90, 98, 106);
            lblInfoIntegracion.Location = new Point(12, 20);
            lblInfoIntegracion.Name = "lblInfoIntegracion";
            lblInfoIntegracion.Size = new Size(322, 32);
            lblInfoIntegracion.Text = "Flota estandar 3t / 5t / 20t (85% vol. util) y consolidacion multi-viaje sobre ruta Dijkstra.";

            btnProcesarCola.BackColor = Color.FromArgb(52, 73, 94);
            btnProcesarCola.FlatStyle = FlatStyle.Flat;
            btnProcesarCola.ForeColor = Color.White;
            btnProcesarCola.Location = new Point(12, 56);
            btnProcesarCola.Name = "btnProcesarCola";
            btnProcesarCola.Size = new Size(155, 32);
            btnProcesarCola.TabIndex = 0;
            btnProcesarCola.Text = "Asignar Carga";
            btnProcesarCola.UseVisualStyleBackColor = false;
            btnProcesarCola.Click += btnProcesarCola_Click;

            btnDescargarFlota.BackColor = Color.FromArgb(240, 242, 245);
            btnDescargarFlota.FlatStyle = FlatStyle.Flat;
            btnDescargarFlota.ForeColor = Color.FromArgb(33, 37, 41);
            btnDescargarFlota.Location = new Point(175, 56);
            btnDescargarFlota.Name = "btnDescargarFlota";
            btnDescargarFlota.Size = new Size(155, 32);
            btnDescargarFlota.TabIndex = 1;
            btnDescargarFlota.Text = "Vaciar Vehiculos";
            btnDescargarFlota.UseVisualStyleBackColor = false;
            btnDescargarFlota.Click += btnDescargarFlota_Click;

            btnPlanificarViajes.BackColor = Color.FromArgb(52, 73, 94);
            btnPlanificarViajes.FlatStyle = FlatStyle.Flat;
            btnPlanificarViajes.ForeColor = Color.White;
            btnPlanificarViajes.Location = new Point(12, 268);
            btnPlanificarViajes.Name = "btnPlanificarViajes";
            btnPlanificarViajes.Size = new Size(155, 34);
            btnPlanificarViajes.TabIndex = 3;
            btnPlanificarViajes.Text = "Planificar Viajes";
            btnPlanificarViajes.UseVisualStyleBackColor = false;
            btnPlanificarViajes.Click += btnPlanificarViajes_Click;

            btnHistorialAuditoria.BackColor = Color.FromArgb(240, 242, 245);
            btnHistorialAuditoria.FlatStyle = FlatStyle.Flat;
            btnHistorialAuditoria.ForeColor = Color.FromArgb(33, 37, 41);
            btnHistorialAuditoria.Location = new Point(175, 268);
            btnHistorialAuditoria.Name = "btnHistorialAuditoria";
            btnHistorialAuditoria.Size = new Size(155, 34);
            btnHistorialAuditoria.TabIndex = 4;
            btnHistorialAuditoria.Text = "Historial Auditoria";
            btnHistorialAuditoria.UseVisualStyleBackColor = false;
            btnHistorialAuditoria.Click += btnHistorialAuditoria_Click;

            dgvColaPendiente.AllowUserToAddRows = false;
            dgvColaPendiente.AllowUserToDeleteRows = false;
            dgvColaPendiente.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvColaPendiente.BackgroundColor = Color.White;
            dgvColaPendiente.BorderStyle = BorderStyle.FixedSingle;
            dgvColaPendiente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvColaPendiente.Columns.AddRange(new DataGridViewColumn[] { colPendGuia, colPendUrgencia, colPendPeso, colPendDestino });
            dgvColaPendiente.Location = new Point(12, 96);
            dgvColaPendiente.Name = "dgvColaPendiente";
            dgvColaPendiente.ReadOnly = true;
            dgvColaPendiente.RowHeadersVisible = false;
            dgvColaPendiente.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvColaPendiente.Size = new Size(318, 164);
            dgvColaPendiente.TabIndex = 2;

            colPendGuia.HeaderText = "Guia";
            colPendGuia.Name = "colPendGuia";
            colPendGuia.ReadOnly = true;

            colPendUrgencia.HeaderText = "Urgencia";
            colPendUrgencia.Name = "colPendUrgencia";
            colPendUrgencia.ReadOnly = true;

            colPendPeso.HeaderText = "Peso kg";
            colPendPeso.Name = "colPendPeso";
            colPendPeso.ReadOnly = true;

            colPendDestino.HeaderText = "Destino";
            colPendDestino.Name = "colPendDestino";
            colPendDestino.ReadOnly = true;

            grpResultadosAsignacion.BackColor = Color.White;
            grpResultadosAsignacion.Controls.Add(dgvResultadosAsignacion);
            grpResultadosAsignacion.Location = new Point(368, 10);
            grpResultadosAsignacion.Name = "grpResultadosAsignacion";
            grpResultadosAsignacion.Size = new Size(790, 294);
            grpResultadosAsignacion.TabIndex = 2;
            grpResultadosAsignacion.TabStop = false;
            grpResultadosAsignacion.Text = "Bitacora de Asignacion de Paquetes a Vehiculos";

            dgvResultadosAsignacion.AllowUserToAddRows = false;
            dgvResultadosAsignacion.AllowUserToDeleteRows = false;
            dgvResultadosAsignacion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultadosAsignacion.BackgroundColor = Color.White;
            dgvResultadosAsignacion.BorderStyle = BorderStyle.None;
            dgvResultadosAsignacion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultadosAsignacion.Columns.AddRange(new DataGridViewColumn[] { colAsigGuia, colAsigUrgencia, colAsigPeso, colAsigVol, colAsigEstado, colAsigVehiculo, colAsigObs });
            dgvResultadosAsignacion.Dock = DockStyle.Fill;
            dgvResultadosAsignacion.Location = new Point(3, 19);
            dgvResultadosAsignacion.Name = "dgvResultadosAsignacion";
            dgvResultadosAsignacion.ReadOnly = true;
            dgvResultadosAsignacion.RowHeadersVisible = false;
            dgvResultadosAsignacion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultadosAsignacion.Size = new Size(784, 272);
            dgvResultadosAsignacion.TabIndex = 0;

            colAsigGuia.FillWeight = 13F;
            colAsigGuia.HeaderText = "Guia";
            colAsigGuia.Name = "colAsigGuia";
            colAsigGuia.ReadOnly = true;

            colAsigUrgencia.FillWeight = 12F;
            colAsigUrgencia.HeaderText = "Urgencia";
            colAsigUrgencia.Name = "colAsigUrgencia";
            colAsigUrgencia.ReadOnly = true;

            colAsigPeso.FillWeight = 10F;
            colAsigPeso.HeaderText = "Peso kg";
            colAsigPeso.Name = "colAsigPeso";
            colAsigPeso.ReadOnly = true;

            colAsigVol.FillWeight = 9F;
            colAsigVol.HeaderText = "Vol. m3";
            colAsigVol.Name = "colAsigVol";
            colAsigVol.ReadOnly = true;

            colAsigEstado.FillWeight = 11F;
            colAsigEstado.HeaderText = "Estado";
            colAsigEstado.Name = "colAsigEstado";
            colAsigEstado.ReadOnly = true;

            colAsigVehiculo.FillWeight = 12F;
            colAsigVehiculo.HeaderText = "Vehiculo";
            colAsigVehiculo.Name = "colAsigVehiculo";
            colAsigVehiculo.ReadOnly = true;

            colAsigObs.FillWeight = 33F;
            colAsigObs.HeaderText = "Observacion";
            colAsigObs.Name = "colAsigObs";
            colAsigObs.ReadOnly = true;

            grpEstadoVehiculosCarga.BackColor = Color.White;
            grpEstadoVehiculosCarga.Controls.Add(dgvEstadoCargaFlota);
            grpEstadoVehiculosCarga.Location = new Point(368, 312);
            grpEstadoVehiculosCarga.Name = "grpEstadoVehiculosCarga";
            grpEstadoVehiculosCarga.Size = new Size(790, 290);
            grpEstadoVehiculosCarga.TabIndex = 3;
            grpEstadoVehiculosCarga.TabStop = false;
            grpEstadoVehiculosCarga.Text = "Capacidad Ocupada por Unidad de Flota";

            dgvEstadoCargaFlota.AllowUserToAddRows = false;
            dgvEstadoCargaFlota.AllowUserToDeleteRows = false;
            dgvEstadoCargaFlota.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEstadoCargaFlota.BackgroundColor = Color.White;
            dgvEstadoCargaFlota.BorderStyle = BorderStyle.None;
            dgvEstadoCargaFlota.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstadoCargaFlota.Columns.AddRange(new DataGridViewColumn[] { colEstVehId, colEstVehModelo, colEstVehPeso, colEstVehUsoPeso, colEstVehVol, colEstVehPaq });
            dgvEstadoCargaFlota.Dock = DockStyle.Fill;
            dgvEstadoCargaFlota.Location = new Point(3, 19);
            dgvEstadoCargaFlota.Name = "dgvEstadoCargaFlota";
            dgvEstadoCargaFlota.ReadOnly = true;
            dgvEstadoCargaFlota.RowHeadersVisible = false;
            dgvEstadoCargaFlota.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstadoCargaFlota.Size = new Size(784, 268);
            dgvEstadoCargaFlota.TabIndex = 0;

            colEstVehId.HeaderText = "Vehiculo";
            colEstVehId.Name = "colEstVehId";
            colEstVehId.ReadOnly = true;

            colEstVehModelo.HeaderText = "Modelo";
            colEstVehModelo.Name = "colEstVehModelo";
            colEstVehModelo.ReadOnly = true;

            colEstVehPeso.HeaderText = "Peso Actual / Max (kg)";
            colEstVehPeso.Name = "colEstVehPeso";
            colEstVehPeso.ReadOnly = true;

            colEstVehUsoPeso.HeaderText = "Uso Peso (%)";
            colEstVehUsoPeso.Name = "colEstVehUsoPeso";
            colEstVehUsoPeso.ReadOnly = true;

            colEstVehVol.HeaderText = "Vol. Actual / Max (m3)";
            colEstVehVol.Name = "colEstVehVol";
            colEstVehVol.ReadOnly = true;

            colEstVehPaq.HeaderText = "Paquetes";
            colEstVehPaq.Name = "colEstVehPaq";
            colEstVehPaq.ReadOnly = true;

            tabBenchmarks.BackColor = Color.FromArgb(245, 246, 248);
            tabBenchmarks.Controls.Add(grpGraficaRendimiento);
            tabBenchmarks.Controls.Add(grpResultadosBusqueda);
            tabBenchmarks.Controls.Add(grpResultadosOrdenamiento);
            tabBenchmarks.Controls.Add(grpControlBenchmark);
            tabBenchmarks.Location = new Point(4, 24);
            tabBenchmarks.Name = "tabBenchmarks";
            tabBenchmarks.Padding = new Padding(3);
            tabBenchmarks.Size = new Size(1172, 614);
            tabBenchmarks.TabIndex = 3;
            tabBenchmarks.Text = "4. Ordenamiento y Benchmarks";

            grpControlBenchmark.BackColor = Color.White;
            grpControlBenchmark.Controls.Add(lblEstadoBenchmark);
            grpControlBenchmark.Controls.Add(btnExportarCsv);
            grpControlBenchmark.Controls.Add(btnEjecutarBenchmark);
            grpControlBenchmark.Controls.Add(numConsultasBusqueda);
            grpControlBenchmark.Controls.Add(lblConsultasBusqueda);
            grpControlBenchmark.Controls.Add(cmbCriterioOrden);
            grpControlBenchmark.Controls.Add(lblCriterioOrden);
            grpControlBenchmark.Location = new Point(12, 10);
            grpControlBenchmark.Name = "grpControlBenchmark";
            grpControlBenchmark.Size = new Size(1146, 72);
            grpControlBenchmark.TabIndex = 0;
            grpControlBenchmark.TabStop = false;
            grpControlBenchmark.Text = "Banco de Pruebas Empirico (10,000 / 50,000 / 100,000 registros)";

            lblCriterioOrden.AutoSize = true;
            lblCriterioOrden.Location = new Point(14, 30);
            lblCriterioOrden.Name = "lblCriterioOrden";
            lblCriterioOrden.Size = new Size(102, 15);
            lblCriterioOrden.Text = "Criterio QuickSort:";

            cmbCriterioOrden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCriterioOrden.Location = new Point(122, 27);
            cmbCriterioOrden.Name = "cmbCriterioOrden";
            cmbCriterioOrden.Size = new Size(145, 23);
            cmbCriterioOrden.TabIndex = 0;

            lblConsultasBusqueda.AutoSize = true;
            lblConsultasBusqueda.Location = new Point(282, 30);
            lblConsultasBusqueda.Name = "lblConsultasBusqueda";
            lblConsultasBusqueda.Size = new Size(115, 15);
            lblConsultasBusqueda.Text = "Consultas busqueda:";

            numConsultasBusqueda.Location = new Point(403, 27);
            numConsultasBusqueda.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            numConsultasBusqueda.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            numConsultasBusqueda.Name = "numConsultasBusqueda";
            numConsultasBusqueda.Size = new Size(80, 23);
            numConsultasBusqueda.TabIndex = 1;
            numConsultasBusqueda.Value = new decimal(new int[] { 300, 0, 0, 0 });

            btnEjecutarBenchmark.BackColor = Color.FromArgb(52, 73, 94);
            btnEjecutarBenchmark.FlatStyle = FlatStyle.Flat;
            btnEjecutarBenchmark.ForeColor = Color.White;
            btnEjecutarBenchmark.Location = new Point(502, 23);
            btnEjecutarBenchmark.Name = "btnEjecutarBenchmark";
            btnEjecutarBenchmark.Size = new Size(195, 32);
            btnEjecutarBenchmark.TabIndex = 2;
            btnEjecutarBenchmark.Text = "Ejecutar Benchmark Completo";
            btnEjecutarBenchmark.UseVisualStyleBackColor = false;
            btnEjecutarBenchmark.Click += btnEjecutarBenchmark_Click;

            btnExportarCsv.BackColor = Color.FromArgb(240, 242, 245);
            btnExportarCsv.FlatStyle = FlatStyle.Flat;
            btnExportarCsv.ForeColor = Color.FromArgb(33, 37, 41);
            btnExportarCsv.Location = new Point(709, 23);
            btnExportarCsv.Name = "btnExportarCsv";
            btnExportarCsv.Size = new Size(130, 32);
            btnExportarCsv.TabIndex = 3;
            btnExportarCsv.Text = "Exportar CSV";
            btnExportarCsv.UseVisualStyleBackColor = false;
            btnExportarCsv.Click += btnExportarCsv_Click;

            lblEstadoBenchmark.AutoSize = true;
            lblEstadoBenchmark.ForeColor = Color.FromArgb(90, 98, 106);
            lblEstadoBenchmark.Location = new Point(854, 31);
            lblEstadoBenchmark.Name = "lblEstadoBenchmark";
            lblEstadoBenchmark.Size = new Size(175, 15);
            lblEstadoBenchmark.Text = "Listo para ejecutar pruebas.";

            grpResultadosOrdenamiento.BackColor = Color.White;
            grpResultadosOrdenamiento.Controls.Add(dgvBenchmarkOrdenamiento);
            grpResultadosOrdenamiento.Location = new Point(12, 90);
            grpResultadosOrdenamiento.Name = "grpResultadosOrdenamiento";
            grpResultadosOrdenamiento.Size = new Size(575, 250);
            grpResultadosOrdenamiento.TabIndex = 1;
            grpResultadosOrdenamiento.TabStop = false;
            grpResultadosOrdenamiento.Text = "Resultados QuickSort O(n log n) - Tiempos de CPU y Comparaciones";

            dgvBenchmarkOrdenamiento.AllowUserToAddRows = false;
            dgvBenchmarkOrdenamiento.AllowUserToDeleteRows = false;
            dgvBenchmarkOrdenamiento.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBenchmarkOrdenamiento.BackgroundColor = Color.White;
            dgvBenchmarkOrdenamiento.BorderStyle = BorderStyle.None;
            dgvBenchmarkOrdenamiento.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBenchmarkOrdenamiento.Columns.AddRange(new DataGridViewColumn[] { colOrdN, colOrdCriterio, colOrdRealMs, colOrdCpuMs, colOrdComp, colOrdInter, colOrdTeorico, colOrdOk });
            dgvBenchmarkOrdenamiento.Dock = DockStyle.Fill;
            dgvBenchmarkOrdenamiento.Location = new Point(3, 19);
            dgvBenchmarkOrdenamiento.Name = "dgvBenchmarkOrdenamiento";
            dgvBenchmarkOrdenamiento.ReadOnly = true;
            dgvBenchmarkOrdenamiento.RowHeadersVisible = false;
            dgvBenchmarkOrdenamiento.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenchmarkOrdenamiento.Size = new Size(569, 228);
            dgvBenchmarkOrdenamiento.TabIndex = 0;

            colOrdN.HeaderText = "N";
            colOrdN.Name = "colOrdN";
            colOrdN.ReadOnly = true;

            colOrdCriterio.HeaderText = "Criterio";
            colOrdCriterio.Name = "colOrdCriterio";
            colOrdCriterio.ReadOnly = true;

            colOrdRealMs.HeaderText = "Real (ms)";
            colOrdRealMs.Name = "colOrdRealMs";
            colOrdRealMs.ReadOnly = true;

            colOrdCpuMs.HeaderText = "CPU (ms)";
            colOrdCpuMs.Name = "colOrdCpuMs";
            colOrdCpuMs.ReadOnly = true;

            colOrdComp.HeaderText = "Comp.";
            colOrdComp.Name = "colOrdComp";
            colOrdComp.ReadOnly = true;

            colOrdInter.HeaderText = "Interc.";
            colOrdInter.Name = "colOrdInter";
            colOrdInter.ReadOnly = true;

            colOrdTeorico.HeaderText = "n log2 n";
            colOrdTeorico.Name = "colOrdTeorico";
            colOrdTeorico.ReadOnly = true;

            colOrdOk.HeaderText = "OK";
            colOrdOk.Name = "colOrdOk";
            colOrdOk.ReadOnly = true;

            grpResultadosBusqueda.BackColor = Color.White;
            grpResultadosBusqueda.Controls.Add(dgvBenchmarkBusqueda);
            grpResultadosBusqueda.Location = new Point(12, 348);
            grpResultadosBusqueda.Name = "grpResultadosBusqueda";
            grpResultadosBusqueda.Size = new Size(575, 254);
            grpResultadosBusqueda.TabIndex = 2;
            grpResultadosBusqueda.TabStop = false;
            grpResultadosBusqueda.Text = "Contraste Busqueda Secuencial O(n) vs Indexada/Binaria O(log n)";

            dgvBenchmarkBusqueda.AllowUserToAddRows = false;
            dgvBenchmarkBusqueda.AllowUserToDeleteRows = false;
            dgvBenchmarkBusqueda.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBenchmarkBusqueda.BackgroundColor = Color.White;
            dgvBenchmarkBusqueda.BorderStyle = BorderStyle.None;
            dgvBenchmarkBusqueda.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBenchmarkBusqueda.Columns.AddRange(new DataGridViewColumn[] { colBusN, colBusMetodo, colBusSecMs, colBusIndMs, colBusCompSec, colBusCompInd, colBusAcel });
            dgvBenchmarkBusqueda.Dock = DockStyle.Fill;
            dgvBenchmarkBusqueda.Location = new Point(3, 19);
            dgvBenchmarkBusqueda.Name = "dgvBenchmarkBusqueda";
            dgvBenchmarkBusqueda.ReadOnly = true;
            dgvBenchmarkBusqueda.RowHeadersVisible = false;
            dgvBenchmarkBusqueda.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenchmarkBusqueda.Size = new Size(569, 232);
            dgvBenchmarkBusqueda.TabIndex = 0;

            colBusN.HeaderText = "N";
            colBusN.Name = "colBusN";
            colBusN.ReadOnly = true;

            colBusMetodo.HeaderText = "Metodo";
            colBusMetodo.Name = "colBusMetodo";
            colBusMetodo.ReadOnly = true;

            colBusSecMs.HeaderText = "Sec. (ms)";
            colBusSecMs.Name = "colBusSecMs";
            colBusSecMs.ReadOnly = true;

            colBusIndMs.HeaderText = "Ind. (ms)";
            colBusIndMs.Name = "colBusIndMs";
            colBusIndMs.ReadOnly = true;

            colBusCompSec.HeaderText = "Comp. Sec.";
            colBusCompSec.Name = "colBusCompSec";
            colBusCompSec.ReadOnly = true;

            colBusCompInd.HeaderText = "Comp. Ind.";
            colBusCompInd.Name = "colBusCompInd";
            colBusCompInd.ReadOnly = true;

            colBusAcel.HeaderText = "Acel. (x)";
            colBusAcel.Name = "colBusAcel";
            colBusAcel.ReadOnly = true;

            grpGraficaRendimiento.BackColor = Color.White;
            grpGraficaRendimiento.Controls.Add(pbGraficaBenchmark);
            grpGraficaRendimiento.Location = new Point(597, 90);
            grpGraficaRendimiento.Name = "grpGraficaRendimiento";
            grpGraficaRendimiento.Size = new Size(561, 512);
            grpGraficaRendimiento.TabIndex = 3;
            grpGraficaRendimiento.TabStop = false;
            grpGraficaRendimiento.Text = "Graficas Comparativas: Rendimiento Empirico vs Complejidad Teorica";

            pbGraficaBenchmark.BackColor = Color.White;
            pbGraficaBenchmark.Dock = DockStyle.Fill;
            pbGraficaBenchmark.Location = new Point(3, 19);
            pbGraficaBenchmark.Name = "pbGraficaBenchmark";
            pbGraficaBenchmark.Size = new Size(555, 490);
            pbGraficaBenchmark.TabIndex = 0;
            pbGraficaBenchmark.TabStop = false;
            pbGraficaBenchmark.Paint += pbGraficaBenchmark_Paint;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(1180, 720);
            Controls.Add(tabPrincipal);
            Controls.Add(barraEstado);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Gestion Logistica y Ruteo Dinamico - Integrante A";
            Load += Form1_Load;
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            barraEstado.ResumeLayout(false);
            barraEstado.PerformLayout();
            tabPrincipal.ResumeLayout(false);
            tabRedLogistica.ResumeLayout(false);
            grpTablaFlota.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFlota).EndInit();
            grpTablaAristas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAristas).EndInit();
            grpTablaNodos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNodos).EndInit();
            grpNuevoVehiculo.ResumeLayout(false);
            grpNuevoVehiculo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numVehVolumen).EndInit();
            ((System.ComponentModel.ISupportInitialize)numVehPeso).EndInit();
            grpNuevaArista.ResumeLayout(false);
            grpNuevaArista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAristaTiempo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAristaDistancia).EndInit();
            grpNuevoNodo.ResumeLayout(false);
            grpNuevoNodo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numNodoY).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNodoX).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNodoCp).EndInit();
            tabRuteoDijkstra.ResumeLayout(false);
            grpTrazaDijkstra.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTrazaDijkstra).EndInit();
            grpMapaRed.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbMapaGrafo).EndInit();
            grpControlDijkstra.ResumeLayout(false);
            grpControlDijkstra.PerformLayout();
            tabAsignacionCarga.ResumeLayout(false);
            grpEstadoVehiculosCarga.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEstadoCargaFlota).EndInit();
            grpResultadosAsignacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResultadosAsignacion).EndInit();
            grpAccionesAsignacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvColaPendiente).EndInit();
            grpAgregarPaqueteCola.ResumeLayout(false);
            grpAgregarPaqueteCola.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPaqCp).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPaqAlto).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPaqAncho).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPaqLargo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPaqPeso).EndInit();
            tabBenchmarks.ResumeLayout(false);
            grpGraficaRendimiento.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbGraficaBenchmark).EndInit();
            grpResultadosBusqueda.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBenchmarkBusqueda).EndInit();
            grpResultadosOrdenamiento.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBenchmarkOrdenamiento).EndInit();
            grpControlBenchmark.ResumeLayout(false);
            grpControlBenchmark.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numConsultasBusqueda).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblSubtitulo;
        private Label lblTitulo;
        private StatusStrip barraEstado;
        private ToolStripStatusLabel lblEstadoGeneral;
        private TabControl tabPrincipal;
        private TabPage tabRedLogistica;
        private GroupBox grpNuevoNodo;
        private Label lblNodoId;
        private TextBox txtNodoId;
        private Label lblNodoNombre;
        private TextBox txtNodoNombre;
        private Label lblNodoTipo;
        private ComboBox cmbNodoTipo;
        private Label lblNodoCp;
        private NumericUpDown numNodoCp;
        private Label lblNodoX;
        private NumericUpDown numNodoX;
        private Label lblNodoY;
        private NumericUpDown numNodoY;
        private Button btnAgregarNodo;
        private Button btnEliminarNodo;
        private GroupBox grpNuevaArista;
        private Label lblAristaOrigen;
        private ComboBox cmbAristaOrigen;
        private Label lblAristaDestino;
        private ComboBox cmbAristaDestino;
        private Label lblAristaDistancia;
        private NumericUpDown numAristaDistancia;
        private Label lblAristaTiempo;
        private NumericUpDown numAristaTiempo;
        private CheckBox chkAristaBidireccional;
        private Button btnAgregarArista;
        private Button btnEliminarArista;
        private GroupBox grpNuevoVehiculo;
        private Label lblVehId;
        private TextBox txtVehId;
        private Label lblVehModelo;
        private TextBox txtVehModelo;
        private Label lblVehPlaca;
        private TextBox txtVehPlaca;
        private Label lblVehPeso;
        private NumericUpDown numVehPeso;
        private Label lblVehVolumen;
        private NumericUpDown numVehVolumen;
        private Button btnAgregarVehiculo;
        private Button btnRestaurarEscenario;
        private GroupBox grpTablaNodos;
        private DataGridView dgvNodos;
        private DataGridViewTextBoxColumn colNodoId;
        private DataGridViewTextBoxColumn colNodoNombre;
        private DataGridViewTextBoxColumn colNodoTipo;
        private DataGridViewTextBoxColumn colNodoCp;
        private GroupBox grpTablaAristas;
        private DataGridView dgvAristas;
        private DataGridViewTextBoxColumn colAriOrigen;
        private DataGridViewTextBoxColumn colAriDestino;
        private DataGridViewTextBoxColumn colAriDistancia;
        private DataGridViewTextBoxColumn colAriTiempo;
        private DataGridViewTextBoxColumn colAriPeaje;
        private GroupBox grpTablaFlota;
        private DataGridView dgvFlota;
        private DataGridViewTextBoxColumn colFlotaId;
        private DataGridViewTextBoxColumn colFlotaModelo;
        private DataGridViewTextBoxColumn colFlotaPlaca;
        private DataGridViewTextBoxColumn colFlotaCapPeso;
        private DataGridViewTextBoxColumn colFlotaCargaActual;
        private DataGridViewTextBoxColumn colFlotaUso;
        private DataGridViewTextBoxColumn colFlotaPaquetes;
        private TabPage tabRuteoDijkstra;
        private GroupBox grpControlDijkstra;
        private Label lblRutaOrigen;
        private ComboBox cmbRutaOrigen;
        private Label lblRutaDestino;
        private ComboBox cmbRutaDestino;
        private Button btnCalcularRuta;
        private Button btnProbarNodoAislado;
        private Label lblResumenRuta;
        private GroupBox grpMapaRed;
        private PictureBox pbMapaGrafo;
        private GroupBox grpTrazaDijkstra;
        private DataGridView dgvTrazaDijkstra;
        private DataGridViewTextBoxColumn colTrazaIter;
        private DataGridViewTextBoxColumn colTrazaNodo;
        private DataGridViewTextBoxColumn colTrazaDist;
        private DataGridViewTextBoxColumn colTrazaRelaj;
        private DataGridViewTextBoxColumn colTrazaVector;
        private TabPage tabAsignacionCarga;
        private GroupBox grpAgregarPaqueteCola;
        private Label lblPaqGuia;
        private TextBox txtPaqGuia;
        private Label lblPaqPeso;
        private NumericUpDown numPaqPeso;
        private Label lblPaqDimensiones;
        private NumericUpDown numPaqLargo;
        private NumericUpDown numPaqAncho;
        private NumericUpDown numPaqAlto;
        private Label lblPreviewVolumetrico;
        private Label lblPaqCp;
        private NumericUpDown numPaqCp;
        private Label lblPaqUrgencia;
        private ComboBox cmbPaqUrgencia;
        private Label lblPaqDestino;
        private ComboBox cmbPaqDestino;
        private Button btnEncolarPaquete;
        private Button btnCargarLoteDemo;
        private GroupBox grpAccionesAsignacion;
        private Label lblInfoIntegracion;
        private Button btnProcesarCola;
        private Button btnDescargarFlota;
        private Button btnPlanificarViajes;
        private Button btnHistorialAuditoria;
        private DataGridView dgvColaPendiente;
        private DataGridViewTextBoxColumn colPendGuia;
        private DataGridViewTextBoxColumn colPendUrgencia;
        private DataGridViewTextBoxColumn colPendPeso;
        private DataGridViewTextBoxColumn colPendDestino;
        private GroupBox grpResultadosAsignacion;
        private DataGridView dgvResultadosAsignacion;
        private DataGridViewTextBoxColumn colAsigGuia;
        private DataGridViewTextBoxColumn colAsigUrgencia;
        private DataGridViewTextBoxColumn colAsigPeso;
        private DataGridViewTextBoxColumn colAsigVol;
        private DataGridViewTextBoxColumn colAsigEstado;
        private DataGridViewTextBoxColumn colAsigVehiculo;
        private DataGridViewTextBoxColumn colAsigObs;
        private GroupBox grpEstadoVehiculosCarga;
        private DataGridView dgvEstadoCargaFlota;
        private DataGridViewTextBoxColumn colEstVehId;
        private DataGridViewTextBoxColumn colEstVehModelo;
        private DataGridViewTextBoxColumn colEstVehPeso;
        private DataGridViewTextBoxColumn colEstVehUsoPeso;
        private DataGridViewTextBoxColumn colEstVehVol;
        private DataGridViewTextBoxColumn colEstVehPaq;
        private TabPage tabBenchmarks;
        private GroupBox grpControlBenchmark;
        private Label lblCriterioOrden;
        private ComboBox cmbCriterioOrden;
        private Label lblConsultasBusqueda;
        private NumericUpDown numConsultasBusqueda;
        private Button btnEjecutarBenchmark;
        private Button btnExportarCsv;
        private Label lblEstadoBenchmark;
        private GroupBox grpResultadosOrdenamiento;
        private DataGridView dgvBenchmarkOrdenamiento;
        private DataGridViewTextBoxColumn colOrdN;
        private DataGridViewTextBoxColumn colOrdCriterio;
        private DataGridViewTextBoxColumn colOrdRealMs;
        private DataGridViewTextBoxColumn colOrdCpuMs;
        private DataGridViewTextBoxColumn colOrdComp;
        private DataGridViewTextBoxColumn colOrdInter;
        private DataGridViewTextBoxColumn colOrdTeorico;
        private DataGridViewTextBoxColumn colOrdOk;
        private GroupBox grpResultadosBusqueda;
        private DataGridView dgvBenchmarkBusqueda;
        private DataGridViewTextBoxColumn colBusN;
        private DataGridViewTextBoxColumn colBusMetodo;
        private DataGridViewTextBoxColumn colBusSecMs;
        private DataGridViewTextBoxColumn colBusIndMs;
        private DataGridViewTextBoxColumn colBusCompSec;
        private DataGridViewTextBoxColumn colBusCompInd;
        private DataGridViewTextBoxColumn colBusAcel;
        private GroupBox grpGraficaRendimiento;
        private PictureBox pbGraficaBenchmark;
    }
}