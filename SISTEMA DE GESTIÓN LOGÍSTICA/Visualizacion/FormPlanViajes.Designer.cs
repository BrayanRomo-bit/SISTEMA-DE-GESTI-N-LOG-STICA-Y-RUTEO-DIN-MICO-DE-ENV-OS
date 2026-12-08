namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Visualizacion
{
    public partial class FormPlanViajes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpConfiguracion = new GroupBox();
            lblCamion = new Label();
            cmbTipoCamion = new ComboBox();
            lblAprovechamiento = new Label();
            numAprovechamiento = new NumericUpDown();
            lblOrigenLote = new Label();
            cmbOrigenLote = new ComboBox();
            btnCalcularViajes = new Button();
            lblResumenPlan = new Label();
            dgvViajes = new DataGridView();
            colViajeNum = new DataGridViewTextBoxColumn();
            colViajeCajas = new DataGridViewTextBoxColumn();
            colViajePesoReal = new DataGridViewTextBoxColumn();
            colViajePesoVol = new DataGridViewTextBoxColumn();
            colViajePesoFact = new DataGridViewTextBoxColumn();
            colViajeVol = new DataGridViewTextBoxColumn();
            colViajeUsoPeso = new DataGridViewTextBoxColumn();
            colViajeUsoVol = new DataGridViewTextBoxColumn();
            colViajeLimitante = new DataGridViewTextBoxColumn();
            colViajeCosto = new DataGridViewTextBoxColumn();
            colViajeGuias = new DataGridViewTextBoxColumn();
            grpConfiguracion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAprovechamiento).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvViajes).BeginInit();
            SuspendLayout();

            grpConfiguracion.BackColor = Color.White;
            grpConfiguracion.Controls.Add(lblResumenPlan);
            grpConfiguracion.Controls.Add(btnCalcularViajes);
            grpConfiguracion.Controls.Add(cmbOrigenLote);
            grpConfiguracion.Controls.Add(lblOrigenLote);
            grpConfiguracion.Controls.Add(numAprovechamiento);
            grpConfiguracion.Controls.Add(lblAprovechamiento);
            grpConfiguracion.Controls.Add(cmbTipoCamion);
            grpConfiguracion.Controls.Add(lblCamion);
            grpConfiguracion.Dock = DockStyle.Top;
            grpConfiguracion.Location = new Point(10, 10);
            grpConfiguracion.Name = "grpConfiguracion";
            grpConfiguracion.Size = new Size(1024, 108);
            grpConfiguracion.TabIndex = 0;
            grpConfiguracion.TabStop = false;
            grpConfiguracion.Text = "Planificador de Viajes y Consolidacion de Cajas (Camiones Homogeneos)";

            lblCamion.AutoSize = true;
            lblCamion.Location = new Point(14, 30);
            lblCamion.Name = "lblCamion";
            lblCamion.Size = new Size(96, 15);
            lblCamion.Text = "Camion estandar:";

            cmbTipoCamion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoCamion.Location = new Point(116, 27);
            cmbTipoCamion.Name = "cmbTipoCamion";
            cmbTipoCamion.Size = new Size(255, 23);
            cmbTipoCamion.TabIndex = 0;

            lblAprovechamiento.AutoSize = true;
            lblAprovechamiento.Location = new Point(386, 30);
            lblAprovechamiento.Name = "lblAprovechamiento";
            lblAprovechamiento.Size = new Size(104, 15);
            lblAprovechamiento.Text = "Volumen util (%):";

            numAprovechamiento.Location = new Point(496, 27);
            numAprovechamiento.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numAprovechamiento.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            numAprovechamiento.Name = "numAprovechamiento";
            numAprovechamiento.Size = new Size(64, 23);
            numAprovechamiento.TabIndex = 1;
            numAprovechamiento.Value = new decimal(new int[] { 85, 0, 0, 0 });

            lblOrigenLote.AutoSize = true;
            lblOrigenLote.Location = new Point(576, 30);
            lblOrigenLote.Name = "lblOrigenLote";
            lblOrigenLote.Size = new Size(88, 15);
            lblOrigenLote.Text = "Lote a despachar:";

            cmbOrigenLote.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrigenLote.Items.AddRange(new object[] { "Cola de prioridad actual", "Simular 500 cajas", "Simular 5,000 cajas" });
            cmbOrigenLote.Location = new Point(672, 27);
            cmbOrigenLote.Name = "cmbOrigenLote";
            cmbOrigenLote.Size = new Size(175, 23);
            cmbOrigenLote.TabIndex = 2;

            btnCalcularViajes.BackColor = Color.FromArgb(52, 73, 94);
            btnCalcularViajes.FlatStyle = FlatStyle.Flat;
            btnCalcularViajes.ForeColor = Color.White;
            btnCalcularViajes.Location = new Point(860, 23);
            btnCalcularViajes.Name = "btnCalcularViajes";
            btnCalcularViajes.Size = new Size(148, 30);
            btnCalcularViajes.TabIndex = 3;
            btnCalcularViajes.Text = "Calcular Viajes";
            btnCalcularViajes.UseVisualStyleBackColor = false;
            btnCalcularViajes.Click += btnCalcularViajes_Click;

            lblResumenPlan.AutoSize = false;
            lblResumenPlan.ForeColor = Color.FromArgb(44, 62, 80);
            lblResumenPlan.Location = new Point(14, 62);
            lblResumenPlan.Name = "lblResumenPlan";
            lblResumenPlan.Size = new Size(994, 38);
            lblResumenPlan.Text = "Seleccione un camion estandar y pulse Calcular Viajes.";

            dgvViajes.AllowUserToAddRows = false;
            dgvViajes.AllowUserToDeleteRows = false;
            dgvViajes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvViajes.BackgroundColor = Color.White;
            dgvViajes.BorderStyle = BorderStyle.FixedSingle;
            dgvViajes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvViajes.Columns.AddRange(new DataGridViewColumn[] { colViajeNum, colViajeCajas, colViajePesoReal, colViajePesoVol, colViajePesoFact, colViajeVol, colViajeUsoPeso, colViajeUsoVol, colViajeLimitante, colViajeCosto, colViajeGuias });
            dgvViajes.Dock = DockStyle.Fill;
            dgvViajes.Location = new Point(10, 118);
            dgvViajes.Name = "dgvViajes";
            dgvViajes.ReadOnly = true;
            dgvViajes.RowHeadersVisible = false;
            dgvViajes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvViajes.Size = new Size(1024, 434);
            dgvViajes.TabIndex = 1;

            colViajeNum.FillWeight = 6F;
            colViajeNum.HeaderText = "Viaje";
            colViajeNum.Name = "colViajeNum";
            colViajeNum.ReadOnly = true;

            colViajeCajas.FillWeight = 7F;
            colViajeCajas.HeaderText = "Cajas";
            colViajeCajas.Name = "colViajeCajas";
            colViajeCajas.ReadOnly = true;

            colViajePesoReal.FillWeight = 9F;
            colViajePesoReal.HeaderText = "Real (kg)";
            colViajePesoReal.Name = "colViajePesoReal";
            colViajePesoReal.ReadOnly = true;

            colViajePesoVol.FillWeight = 9F;
            colViajePesoVol.HeaderText = "Vol. (kg)";
            colViajePesoVol.Name = "colViajePesoVol";
            colViajePesoVol.ReadOnly = true;

            colViajePesoFact.FillWeight = 10F;
            colViajePesoFact.HeaderText = "Facturable";
            colViajePesoFact.Name = "colViajePesoFact";
            colViajePesoFact.ReadOnly = true;

            colViajeVol.FillWeight = 8F;
            colViajeVol.HeaderText = "Vol. m3";
            colViajeVol.Name = "colViajeVol";
            colViajeVol.ReadOnly = true;

            colViajeUsoPeso.FillWeight = 8F;
            colViajeUsoPeso.HeaderText = "Uso Peso";
            colViajeUsoPeso.Name = "colViajeUsoPeso";
            colViajeUsoPeso.ReadOnly = true;

            colViajeUsoVol.FillWeight = 8F;
            colViajeUsoVol.HeaderText = "Uso Vol.";
            colViajeUsoVol.Name = "colViajeUsoVol";
            colViajeUsoVol.ReadOnly = true;

            colViajeLimitante.FillWeight = 8F;
            colViajeLimitante.HeaderText = "Limite";
            colViajeLimitante.Name = "colViajeLimitante";
            colViajeLimitante.ReadOnly = true;

            colViajeCosto.FillWeight = 10F;
            colViajeCosto.HeaderText = "Costo MXN";
            colViajeCosto.Name = "colViajeCosto";
            colViajeCosto.ReadOnly = true;

            colViajeGuias.FillWeight = 17F;
            colViajeGuias.HeaderText = "Rango de Guias";
            colViajeGuias.Name = "colViajeGuias";
            colViajeGuias.ReadOnly = true;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(1044, 562);
            Controls.Add(dgvViajes);
            Controls.Add(grpConfiguracion);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(920, 480);
            Name = "FormPlanViajes";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Planificacion Multi-Viaje sobre Ruta Optima";
            Load += FormPlanViajes_Load;
            grpConfiguracion.ResumeLayout(false);
            grpConfiguracion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAprovechamiento).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvViajes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpConfiguracion;
        private Label lblCamion;
        private ComboBox cmbTipoCamion;
        private Label lblAprovechamiento;
        private NumericUpDown numAprovechamiento;
        private Label lblOrigenLote;
        private ComboBox cmbOrigenLote;
        private Button btnCalcularViajes;
        private Label lblResumenPlan;
        private DataGridView dgvViajes;
        private DataGridViewTextBoxColumn colViajeNum;
        private DataGridViewTextBoxColumn colViajeCajas;
        private DataGridViewTextBoxColumn colViajePesoReal;
        private DataGridViewTextBoxColumn colViajePesoVol;
        private DataGridViewTextBoxColumn colViajePesoFact;
        private DataGridViewTextBoxColumn colViajeVol;
        private DataGridViewTextBoxColumn colViajeUsoPeso;
        private DataGridViewTextBoxColumn colViajeUsoVol;
        private DataGridViewTextBoxColumn colViajeLimitante;
        private DataGridViewTextBoxColumn colViajeCosto;
        private DataGridViewTextBoxColumn colViajeGuias;
    }
}
