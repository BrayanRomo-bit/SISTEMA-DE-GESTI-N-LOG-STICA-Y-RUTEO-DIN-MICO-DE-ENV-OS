using System;
using System.Windows.Forms;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Visualizacion
{
    /// <summary>Ventana de solo lectura con el historial de auditoría (RF-09).</summary>
    public sealed class FormHistorialAuditoria : Form
    {
        public FormHistorialAuditoria(RegistroAuditoria[] historial)
        {
            if (historial is null) throw new ArgumentNullException(nameof(historial));

            Text = "Historial de auditoría";
            Width = 900;
            Height = 450;
            StartPosition = FormStartPosition.CenterParent;

            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            grid.Columns.Add("Instante", "Instante (UTC)");
            grid.Columns.Add("Operacion", "Operación");
            grid.Columns.Add("Guia", "Guía");
            grid.Columns.Add("Anterior", "Estado anterior");
            grid.Columns.Add("Nuevo", "Estado nuevo");
            grid.Columns.Add("Descripcion", "Descripción");

            foreach (RegistroAuditoria r in historial)
            {
                grid.Rows.Add(
                    r.InstanteUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                    r.Operacion.ToString(),
                    r.NumeroGuia,
                    r.EstadoAnterior.ToString(),
                    r.EstadoNuevo.ToString(),
                    r.Descripcion);
            }

            Controls.Add(grid);
        }
    }
}