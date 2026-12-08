using System.Drawing.Drawing2D;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Visualizacion
{
    public sealed class RenderizadorGraficaBenchmark
    {
        public void Dibujar(
            Graphics g,
            Rectangle area,
            ResultadoBenchmarkOrdenamiento[] ordenamiento,
            ResultadoBenchmarkBusqueda[] busqueda)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            using Font fuenteTitulo = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            using Font fuenteEtiqueta = new Font("Segoe UI", 8F, FontStyle.Regular);
            using SolidBrush brochaTexto = new SolidBrush(Color.FromArgb(33, 37, 41));
            using SolidBrush brochaSecundaria = new SolidBrush(Color.FromArgb(100, 108, 116));

            if (ordenamiento.Length == 0 && busqueda.Length == 0)
            {
                string mensaje = "Ejecute el banco de pruebas para visualizar las curvas empiricas y teoricas.";
                SizeF tam = g.MeasureString(mensaje, fuenteEtiqueta);
                g.DrawString(mensaje, fuenteEtiqueta, brochaSecundaria,
                    (area.Width - tam.Width) / 2f,
                    (area.Height - tam.Height) / 2f);
                return;
            }

            int mitadAlto = area.Height / 2;
            Rectangle panelSuperior = new Rectangle(10, 8, area.Width - 20, mitadAlto - 14);
            Rectangle panelInferior = new Rectangle(10, mitadAlto + 6, area.Width - 20, area.Height - mitadAlto - 16);

            DibujarGraficaOrdenamiento(g, panelSuperior, ordenamiento, fuenteTitulo, fuenteEtiqueta, brochaTexto, brochaSecundaria);
            DibujarGraficaBusqueda(g, panelInferior, busqueda, fuenteTitulo, fuenteEtiqueta, brochaTexto, brochaSecundaria);
        }

        private static void DibujarGraficaOrdenamiento(
            Graphics g,
            Rectangle rect,
            ResultadoBenchmarkOrdenamiento[] datos,
            Font fuenteTitulo,
            Font fuenteEtiqueta,
            Brush brochaTexto,
            Brush brochaSecundaria)
        {
            g.DrawString("QuickSort: Tiempo Empirico (ms) vs Curva Teorica Escalada O(n log n)", fuenteTitulo, brochaTexto, rect.X + 4, rect.Y + 2);

            if (datos.Length == 0)
            {
                return;
            }

            Rectangle trama = new Rectangle(rect.X + 54, rect.Y + 28, rect.Width - 74, rect.Height - 58);
            if (trama.Width < 40 || trama.Height < 40)
            {
                return;
            }

            double maxTiempo = 1.0;
            double maxTeorico = 1.0;
            for (int i = 0; i < datos.Length; i++)
            {
                if (datos[i].TiempoRealMs > maxTiempo) maxTiempo = datos[i].TiempoRealMs;
                if (datos[i].TiempoCpuMs > maxTiempo) maxTiempo = datos[i].TiempoCpuMs;
                if (datos[i].ValorTeoricoNLogN > maxTeorico) maxTeorico = datos[i].ValorTeoricoNLogN;
            }

            double factorEscalaTeorica = datos[datos.Length - 1].TiempoRealMs / Math.Max(1.0, datos[datos.Length - 1].ValorTeoricoNLogN);
            double limiteY = maxTiempo * 1.18;

            DibujarEjes(g, trama, limiteY, fuenteEtiqueta, brochaSecundaria);

            PointF[] puntosReal = new PointF[datos.Length];
            PointF[] puntosTeorico = new PointF[datos.Length];

            for (int i = 0; i < datos.Length; i++)
            {
                float x = datos.Length == 1
                    ? trama.X + (trama.Width / 2f)
                    : trama.X + (i * (trama.Width / (float)(datos.Length - 1)));
                float yReal = trama.Bottom - (float)((datos[i].TiempoRealMs / limiteY) * trama.Height);
                float yTeo = trama.Bottom - (float)(((datos[i].ValorTeoricoNLogN * factorEscalaTeorica) / limiteY) * trama.Height);

                puntosReal[i] = new PointF(x, yReal);
                puntosTeorico[i] = new PointF(x, yTeo);

                string lblN = $"{datos[i].CantidadElementos / 1000}k";
                SizeF tamN = g.MeasureString(lblN, fuenteEtiqueta);
                g.DrawString(lblN, fuenteEtiqueta, brochaSecundaria, x - (tamN.Width / 2f), trama.Bottom + 4);
            }

            using Pen plumaReal = new Pen(Color.FromArgb(44, 62, 80), 2.4f);
            using Pen plumaTeorica = new Pen(Color.FromArgb(140, 150, 160), 2.0f) { DashStyle = DashStyle.Dash };
            using SolidBrush brochaPunto = new SolidBrush(Color.FromArgb(44, 62, 80));

            if (datos.Length > 1)
            {
                g.DrawLines(plumaTeorica, puntosTeorico);
                g.DrawLines(plumaReal, puntosReal);
            }

            for (int i = 0; i < datos.Length; i++)
            {
                g.FillEllipse(brochaPunto, puntosReal[i].X - 4, puntosReal[i].Y - 4, 8, 8);
                g.DrawString($"{datos[i].TiempoRealMs:F1} ms", fuenteEtiqueta, brochaTexto, puntosReal[i].X - 18, puntosReal[i].Y - 17);
            }

            g.DrawLine(plumaReal, trama.X + 8, rect.Bottom - 10, trama.X + 28, rect.Bottom - 10);
            g.DrawString("Empirico (ms)", fuenteEtiqueta, brochaTexto, trama.X + 32, rect.Bottom - 16);

            g.DrawLine(plumaTeorica, trama.X + 135, rect.Bottom - 10, trama.X + 155, rect.Bottom - 10);
            g.DrawString("Teorico O(n log n)", fuenteEtiqueta, brochaSecundaria, trama.X + 160, rect.Bottom - 16);
        }

        private static void DibujarGraficaBusqueda(
            Graphics g,
            Rectangle rect,
            ResultadoBenchmarkBusqueda[] datos,
            Font fuenteTitulo,
            Font fuenteEtiqueta,
            Brush brochaTexto,
            Brush brochaSecundaria)
        {
            string metodo = datos.Length > 0 ? datos[0].MetodoComparado : "Indexada";
            g.DrawString($"Busqueda: Secuencial O(n) vs {metodo} (ms)", fuenteTitulo, brochaTexto, rect.X + 4, rect.Y + 2);

            if (datos.Length == 0)
            {
                return;
            }

            Rectangle trama = new Rectangle(rect.X + 54, rect.Y + 28, rect.Width - 74, rect.Height - 58);
            if (trama.Width < 40 || trama.Height < 40)
            {
                return;
            }

            double maxTiempo = 1.0;
            for (int i = 0; i < datos.Length; i++)
            {
                if (datos[i].TiempoSecuencialMs > maxTiempo) maxTiempo = datos[i].TiempoSecuencialMs;
                if (datos[i].TiempoIndexadoMs > maxTiempo) maxTiempo = datos[i].TiempoIndexadoMs;
            }

            double limiteY = maxTiempo * 1.18;
            DibujarEjes(g, trama, limiteY, fuenteEtiqueta, brochaSecundaria);

            using SolidBrush brochaSecuencial = new SolidBrush(Color.FromArgb(150, 160, 170));
            using SolidBrush brochaIndexado = new SolidBrush(Color.FromArgb(44, 62, 80));

            float anchoGrupo = trama.Width / (float)datos.Length;
            float anchoBarra = Math.Min(36f, anchoGrupo * 0.28f);

            for (int i = 0; i < datos.Length; i++)
            {
                float centroGrupo = trama.X + (i * anchoGrupo) + (anchoGrupo / 2f);

                float altoSec = Math.Max(2f, (float)((datos[i].TiempoSecuencialMs / limiteY) * trama.Height));
                float altoInd = Math.Max(2f, (float)((datos[i].TiempoIndexadoMs / limiteY) * trama.Height));

                RectangleF barraSec = new RectangleF(centroGrupo - anchoBarra - 3, trama.Bottom - altoSec, anchoBarra, altoSec);
                RectangleF barraInd = new RectangleF(centroGrupo + 3, trama.Bottom - altoInd, anchoBarra, altoInd);

                g.FillRectangle(brochaSecuencial, barraSec);
                g.FillRectangle(brochaIndexado, barraInd);

                g.DrawString($"{datos[i].TiempoSecuencialMs:F1}", fuenteEtiqueta, brochaSecundaria, barraSec.X, barraSec.Y - 15);
                g.DrawString($"{datos[i].TiempoIndexadoMs:F2}", fuenteEtiqueta, brochaTexto, barraInd.X, barraInd.Y - 15);

                string lblN = $"{datos[i].CantidadElementos / 1000}k";
                SizeF tamN = g.MeasureString(lblN, fuenteEtiqueta);
                g.DrawString(lblN, fuenteEtiqueta, brochaSecundaria, centroGrupo - (tamN.Width / 2f), trama.Bottom + 4);
            }

            g.FillRectangle(brochaSecuencial, trama.X + 8, rect.Bottom - 14, 12, 10);
            g.DrawString("Secuencial O(n)", fuenteEtiqueta, brochaSecundaria, trama.X + 24, rect.Bottom - 16);

            g.FillRectangle(brochaIndexado, trama.X + 145, rect.Bottom - 14, 12, 10);
            g.DrawString("Indexada/Binaria O(log n)", fuenteEtiqueta, brochaTexto, trama.X + 161, rect.Bottom - 16);
        }

        private static void DibujarEjes(Graphics g, Rectangle trama, double limiteY, Font fuente, Brush brochaSecundaria)
        {
            using Pen plumaEje = new Pen(Color.FromArgb(180, 188, 196), 1.2f);
            using Pen plumaGuia = new Pen(Color.FromArgb(236, 239, 242), 1f);

            for (int paso = 0; paso <= 4; paso++)
            {
                float y = trama.Bottom - (paso * (trama.Height / 4f));
                double valor = (limiteY / 4.0) * paso;
                g.DrawLine(plumaGuia, trama.Left, y, trama.Right, y);
                string etiqueta = $"{valor:F1}";
                SizeF tam = g.MeasureString(etiqueta, fuente);
                g.DrawString(etiqueta, fuente, brochaSecundaria, trama.Left - tam.Width - 6, y - (tam.Height / 2f));
            }

            g.DrawLine(plumaEje, trama.Left, trama.Top, trama.Left, trama.Bottom);
            g.DrawLine(plumaEje, trama.Left, trama.Bottom, trama.Right, trama.Bottom);
        }
    }
}
