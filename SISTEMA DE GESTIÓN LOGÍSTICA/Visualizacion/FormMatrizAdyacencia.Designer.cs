namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Visualizacion
{
    public partial class FormMatrizAdyacencia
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
            pnlSuperior = new Panel();
            lblInstruccion = new Label();
            chkSimetrica = new CheckBox();
            btnAplicar = new Button();
            btnCancelar = new Button();
            dgvMatriz = new DataGridView();
            pnlSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMatriz).BeginInit();
            SuspendLayout();

            pnlSuperior.BackColor = Color.White;
            pnlSuperior.BorderStyle = BorderStyle.FixedSingle;
            pnlSuperior.Controls.Add(btnCancelar);
            pnlSuperior.Controls.Add(btnAplicar);
            pnlSuperior.Controls.Add(chkSimetrica);
            pnlSuperior.Controls.Add(lblInstruccion);
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Location = new Point(10, 10);
            pnlSuperior.Name = "pnlSuperior";
            pnlSuperior.Size = new Size(760, 74);
            pnlSuperior.TabIndex = 0;

            lblInstruccion.AutoSize = true;
            lblInstruccion.ForeColor = Color.FromArgb(44, 62, 80);
            lblInstruccion.Location = new Point(12, 10);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.Size = new Size(510, 15);
            lblInstruccion.Text = "Edite las distancias en km. Use 0, '-' o 'INF' para desconectar dos nodos (la diagonal es fija en 0).";

            chkSimetrica.AutoSize = true;
            chkSimetrica.Checked = true;
            chkSimetrica.CheckState = CheckState.Checked;
            chkSimetrica.Location = new Point(12, 38);
            chkSimetrica.Name = "chkSimetrica";
            chkSimetrica.Size = new Size(218, 19);
            chkSimetrica.TabIndex = 0;
            chkSimetrica.Text = "Mantener matriz simetrica (bidireccional)";

            btnAplicar.BackColor = Color.FromArgb(52, 73, 94);
            btnAplicar.FlatStyle = FlatStyle.Flat;
            btnAplicar.ForeColor = Color.White;
            btnAplicar.Location = new Point(512, 32);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(120, 30);
            btnAplicar.TabIndex = 1;
            btnAplicar.Text = "Aplicar Cambios";
            btnAplicar.UseVisualStyleBackColor = false;
            btnAplicar.Click += btnAplicar_Click;

            btnCancelar.BackColor = Color.FromArgb(240, 242, 245);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.ForeColor = Color.FromArgb(33, 37, 41);
            btnCancelar.Location = new Point(640, 32);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(106, 30);
            btnCancelar.TabIndex = 2;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;

            dgvMatriz.AllowUserToAddRows = false;
            dgvMatriz.AllowUserToDeleteRows = false;
            dgvMatriz.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMatriz.BackgroundColor = Color.White;
            dgvMatriz.BorderStyle = BorderStyle.FixedSingle;
            dgvMatriz.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMatriz.Dock = DockStyle.Fill;
            dgvMatriz.Location = new Point(10, 84);
            dgvMatriz.Name = "dgvMatriz";
            dgvMatriz.RowHeadersWidth = 86;
            dgvMatriz.Size = new Size(760, 386);
            dgvMatriz.TabIndex = 1;
            dgvMatriz.CellEndEdit += dgvMatriz_CellEndEdit;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 248);
            ClientSize = new Size(780, 480);
            Controls.Add(dgvMatriz);
            Controls.Add(pnlSuperior);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            MinimumSize = new Size(680, 420);
            Name = "FormMatrizAdyacencia";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Editor de Matriz de Adyacencia (km)";
            Load += FormMatrizAdyacencia_Load;
            pnlSuperior.ResumeLayout(false);
            pnlSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMatriz).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSuperior;
        private Label lblInstruccion;
        private CheckBox chkSimetrica;
        private Button btnAplicar;
        private Button btnCancelar;
        private DataGridView dgvMatriz;
    }
}
