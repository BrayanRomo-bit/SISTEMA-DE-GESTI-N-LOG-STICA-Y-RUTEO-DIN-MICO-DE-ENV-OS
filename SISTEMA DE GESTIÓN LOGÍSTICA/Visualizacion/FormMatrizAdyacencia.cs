using System.Globalization;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Visualizacion
{
    public partial class FormMatrizAdyacencia : Form
    {
        private readonly IGrafoPonderado _grafo;
        private bool _sincronizando;

        public FormMatrizAdyacencia(IGrafoPonderado grafo)
        {
            InitializeComponent();
            _grafo = grafo ?? throw new ArgumentNullException(nameof(grafo));
        }

        private void FormMatrizAdyacencia_Load(object? sender, EventArgs e)
        {
            CargarMatriz();
        }

        private void CargarMatriz()
        {
            NodoDistribucion[] nodos = _grafo.ObtenerTodosLosNodos();
            double[,] matriz = _grafo.ObtenerMatrizAdyacencia();

            dgvMatriz.Columns.Clear();
            dgvMatriz.Rows.Clear();

            for (int i = 0; i < nodos.Length; i++)
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn
                {
                    Name = $"col_{i}",
                    HeaderText = nodos[i].Id,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                dgvMatriz.Columns.Add(col);
            }

            for (int i = 0; i < nodos.Length; i++)
            {
                int rowIndex = dgvMatriz.Rows.Add();
                dgvMatriz.Rows[rowIndex].HeaderCell.Value = nodos[i].Id;

                for (int j = 0; j < nodos.Length; j++)
                {
                    DataGridViewCell celda = dgvMatriz.Rows[rowIndex].Cells[j];
                    if (i == j)
                    {
                        celda.Value = "0";
                        celda.ReadOnly = true;
                        celda.Style.BackColor = Color.FromArgb(240, 242, 245);
                        celda.Style.ForeColor = Color.FromArgb(100, 108, 116);
                    }
                    else
                    {
                        double val = matriz[i, j];
                        celda.Value = double.IsPositiveInfinity(val)
                            ? "-"
                            : val.ToString("F1", CultureInfo.InvariantCulture);
                    }
                }
            }
        }

        private void dgvMatriz_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (_sincronizando || e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex == e.ColumnIndex)
            {
                return;
            }

            string texto = (dgvMatriz.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? string.Empty).Trim();
            string normalizado = NormalizarValorCelda(texto, out bool valido);

            if (!valido)
            {
                MessageBox.Show("Ingrese un numero positivo (km) o '-', '0', 'INF' para quitar la conexion.", "Valor Invalido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CargarMatriz();
                return;
            }

            _sincronizando = true;
            dgvMatriz.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = normalizado;
            if (chkSimetrica.Checked)
            {
                dgvMatriz.Rows[e.ColumnIndex].Cells[e.RowIndex].Value = normalizado;
            }
            _sincronizando = false;
        }

        private void btnAplicar_Click(object? sender, EventArgs e)
        {
            int n = dgvMatriz.Rows.Count;
            double[,] nuevaMatriz = new double[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                    {
                        nuevaMatriz[i, j] = 0.0;
                        continue;
                    }

                    string texto = (dgvMatriz.Rows[i].Cells[j].Value?.ToString() ?? string.Empty).Trim();
                    if (!IntentarParsearDistancia(texto, out double dist))
                    {
                        MessageBox.Show($"Valor invalido en celda ({i + 1}, {j + 1}): '{texto}'.", "Matriz de Adyacencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    nuevaMatriz[i, j] = dist;
                }
            }

            _grafo.AplicarMatrizAdyacencia(nuevaMatriz, chkSimetrica.Checked);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static string NormalizarValorCelda(string texto, out bool valido)
        {
            valido = IntentarParsearDistancia(texto, out double dist);
            if (!valido)
            {
                return "-";
            }

            return double.IsPositiveInfinity(dist) ? "-" : dist.ToString("F1", CultureInfo.InvariantCulture);
        }

        private static bool IntentarParsearDistancia(string texto, out double distancia)
        {
            if (string.IsNullOrWhiteSpace(texto)
                || texto == "-"
                || string.Equals(texto, "INF", StringComparison.OrdinalIgnoreCase)
                || texto == "∞")
            {
                distancia = double.PositiveInfinity;
                return true;
            }

            string limpio = texto.Replace(',', '.');
            if (double.TryParse(limpio, NumberStyles.Float, CultureInfo.InvariantCulture, out double numero))
            {
                if (numero <= 0)
                {
                    distancia = double.PositiveInfinity;
                    return true;
                }

                distancia = Math.Round(numero, 2);
                return true;
            }

            distancia = double.PositiveInfinity;
            return false;
        }
    }
}
