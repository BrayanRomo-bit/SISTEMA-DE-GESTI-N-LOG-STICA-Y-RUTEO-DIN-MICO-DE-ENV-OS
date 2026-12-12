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

            using Font fuenteTitulo = new Font("Segoe UI", 9.0F, FontStyle.Bold);
            using Font fuenteEtiqueta = new Font("Segoe UI", 7.6F, FontStyle.Regular);
            using Font fuentePequena = new Font("Segoe UI", 7.0F, FontStyle.Regular);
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
            Rectangle panelSuperior = new Rectangle(10, 6, area.Width - 20, mitadAlto - 12);
            Rectangle panelInferior = new Rectangle(10, mitadAlto + 4, area.Width - 20, area.Height - mitadAlto - 12);

            DibujarGraficaOrdenamiento(g, panelSuperior, ordenamiento, fuenteTitulo, fuenteEtiqueta, fuentePequena, brochaTexto, brochaSecundaria);
            DibujarGraficaBusqueda(g, panelInferior, busqueda, fuenteTitulo, fuenteEtiqueta, fuentePequena, brochaTexto, brochaSecundaria);
        }

        private static void DibujarGraficaOrdenamiento(
            Graphics g,
            Rectangle rect,
            ResultadoBenchmarkOrdenamiento[] datos,
            Font fuenteTitulo,
            Font fuenteEtiqueta,
            Font fuentePequena,
            Brush brochaTexto,
            Brush brochaSecundaria)
        {
            g.DrawString("QuickSort: Tiempo Real / CPU (ms) vs Curva Teorica Escalada O(n log n)", fuenteTitulo, brochaTexto, rect.X + 4, rect.Y + 2);

            if (datos.Length == 0)
            {
                return;
            }

            Rectangle trama = new Rectangle(rect.X + 54, rect.Y + 26, rect.Width - 72, rect.Height - 58);
            if (trama.Width < 40 || trama.Height < 40)
            {
                return;
            }

            double maxTiempo = 1.0;
            for (int i = 0; i < datos.Length; i++)
            {
                if (datos[i].TiempoRealMs > maxTiempo) maxTiempo = datos[i].TiempoRealMs;
                if (datos[i].TiempoCpuMs > maxTiempo) maxTiempo = datos[i].TiempoCpuMs;
            }

            double factorEscalaTeorica = datos[datos.Length - 1].TiempoRealMs / Math.Max(1.0, datos[datos.Length - 1].ValorTeoricoNLogN);
            double limiteY = maxTiempo * 1.22;

            DibujarEjesLineales(g, trama, limiteY, fuentePequena, brochaSecundaria);

            PointF[] puntosReal = new PointF[datos.Length];
            PointF[] puntosCpu = new PointF[datos.Length];
            PointF[] puntosTeorico = new PointF[datos.Length];

            for (int i = 0; i < datos.Length; i++)
            {
                float x = datos.Length == 1
                    ? trama.X + (trama.Width / 2f)
                    : trama.X + (i * (trama.Width / (float)(datos.Length - 1)));
                float yReal = trama.Bottom - (float)((datos[i].TiempoRealMs / limiteY) * trama.Height);
                float yCpu = trama.Bottom - (float)((datos[i].TiempoCpuMs / limiteY) * trama.Height);
                float yTeo = trama.Bottom - (float)(((datos[i].ValorTeoricoNLogN * factorEscalaTeorica) / limiteY) * trama.Height);

                puntosReal[i] = new PointF(x, yReal);
                puntosCpu[i] = new PointF(x, yCpu);
                puntosTeorico[i] = new PointF(x, yTeo);

                string lblN = FormatearN(datos[i].CantidadElementos);
                SizeF tamN = g.MeasureString(lblN, fuenteEtiqueta);
                g.DrawString(lblN, fuenteEtiqueta, brochaSecundaria, x - (tamN.Width / 2f), trama.Bottom + 3);
            }

            using Pen plumaReal = new Pen(Color.FromArgb(31, 78, 121), 2.4f);
            using Pen plumaCpu = new Pen(Color.FromArgb(22, 160, 133), 1.8f);
            using Pen plumaTeorica = new Pen(Color.FromArgb(148, 163, 184), 1.8f) { DashStyle = DashStyle.Dash };
            using SolidBrush brochaReal = new SolidBrush(Color.FromArgb(31, 78, 121));
            using SolidBrush brochaCpu = new SolidBrush(Color.FromArgb(22, 160, 133));

            if (datos.Length > 1)
            {
                g.DrawLines(plumaTeorica, puntosTeorico);
                g.DrawLines(plumaCpu, puntosCpu);
                g.DrawLines(plumaReal, puntosReal);
            }

            for (int i = 0; i < datos.Length; i++)
            {
                g.FillEllipse(brochaCpu, puntosCpu[i].X - 3, puntosCpu[i].Y - 3, 6, 6);
                g.FillEllipse(brochaReal, puntosReal[i].X - 4, puntosReal[i].Y - 4, 8, 8);
                string txt = $"{datos[i].TiempoRealMs:F1} ms";
                SizeF tam = g.MeasureString(txt, fuentePequena);
                float tx = Math.Clamp(puntosReal[i].X - (tam.Width / 2f), trama.Left, trama.Right - tam.Width);
                g.DrawString(txt, fuentePequena, brochaTexto, tx, Math.Max(trama.Top - 12, puntosReal[i].Y - 16));
            }

            int ly = rect.Bottom - 11;
            int lx = trama.X + 4;
            g.DrawLine(plumaReal, lx, ly, lx + 18, ly);
            g.DrawString("Real (ms)", fuentePequena, brochaTexto, lx + 22, ly - 6);
            lx += 82;

            g.DrawLine(plumaCpu, lx, ly, lx + 18, ly);
            g.DrawString("CPU (ms)", fuentePequena, brochaTexto, lx + 22, ly - 6);
            lx += 80;

            g.DrawLine(plumaTeorica, lx, ly, lx + 18, ly);
            g.DrawString("Teorico O(n log n)", fuentePequena, brochaSecundaria, lx + 22, ly - 6);
        }

        private static void DibujarGraficaBusqueda(
            Graphics g,
            Rectangle rect,
            ResultadoBenchmarkBusqueda[] datos,
            Font fuenteTitulo,
            Font fuenteEtiqueta,
            Font fuentePequena,
            Brush brochaTexto,
            Brush brochaSecundaria)
        {
            if (datos.Length == 0)
            {
                g.DrawString("Busqueda: Comparativa de Tiempos (ms)", fuenteTitulo, brochaTexto, rect.X + 4, rect.Y + 2);
                return;
            }

            List<int> tamanos = new List<int>();
            List<string> metodos = new List<string>();
            double maxTiempo = 0.001;
            double minTiempo = double.MaxValue;

            for (int i = 0; i < datos.Length; i++)
            {
                if (!tamanos.Contains(datos[i].CantidadElementos))
                {
                    tamanos.Add(datos[i].CantidadElementos);
                }
                if (!metodos.Contains(datos[i].MetodoComparado))
                {
                    metodos.Add(datos[i].MetodoComparado);
                }

                maxTiempo = Math.Max(maxTiempo, Math.Max(datos[i].TiempoSecuencialMs, datos[i].TiempoIndexadoMs));
                minTiempo = Math.Min(minTiempo, Math.Min(datos[i].TiempoSecuencialMs, datos[i].TiempoIndexadoMs));
            }
            tamanos.Sort();

            bool usarEscalaLog = (maxTiempo / Math.Max(0.001, minTiempo)) > 25.0;
            string sufijoEscala = usarEscalaLog ? " [escala log10]" : " [escala lineal]";
            string titulo = metodos.Count > 1
                ? $"Busqueda: Secuencial O(n) vs Binaria vs ABB vs Hash (ms){sufijoEscala}"
                : $"Busqueda: Secuencial O(n) vs {AcortarNombreMetodo(metodos[0])} (ms){sufijoEscala}";
            g.DrawString(titulo, fuenteTitulo, brochaTexto, rect.X + 4, rect.Y + 2);

            Rectangle trama = new Rectangle(rect.X + 54, rect.Y + 26, rect.Width - 72, rect.Height - 58);
            if (trama.Width < 40 || trama.Height < 40)
            {
                return;
            }

            double logMin = Math.Floor(Math.Log10(Math.Max(0.001, minTiempo)));
            double logMax = Math.Ceiling(Math.Log10(Math.Max(1.0, maxTiempo * 1.35)));
            if (logMax <= logMin) logMax = logMin + 1;
            double limiteYLineal = maxTiempo * 1.22;

            if (usarEscalaLog)
            {
                DibujarEjesLogaritmicos(g, trama, logMin, logMax, fuentePequena, brochaSecundaria);
            }
            else
            {
                DibujarEjesLineales(g, trama, limiteYLineal, fuentePequena, brochaSecundaria);
            }

            int seriesPorGrupo = 1 + metodos.Count; // Secuencial + cada metodo comparado
            float anchoGrupo = trama.Width / (float)tamanos.Count;
            float margenInternoGrupo = Math.Max(10f, anchoGrupo * 0.14f);
            float anchoUtilGrupo = Math.Max(16f, anchoGrupo - (margenInternoGrupo * 2f));
            float separacion = 3f;
            float anchoBarra = Math.Min(30f, Math.Max(6f, (anchoUtilGrupo - (separacion * (seriesPorGrupo - 1))) / seriesPorGrupo));
            float anchoTotalBarras = (anchoBarra * seriesPorGrupo) + (separacion * (seriesPorGrupo - 1));

            for (int gIdx = 0; gIdx < tamanos.Count; gIdx++)
            {
                int n = tamanos[gIdx];
                float centroGrupo = trama.X + (gIdx * anchoGrupo) + (anchoGrupo / 2f);
                float inicioX = centroGrupo - (anchoTotalBarras / 2f);

                // Encontrar secuencial para este N
                double tiempoSec = 0.001;
                for (int i = 0; i < datos.Length; i++)
                {
                    if (datos[i].CantidadElementos == n)
                    {
                        tiempoSec = datos[i].TiempoSecuencialMs;
                        break;
                    }
                }

                // Serie 0: Secuencial O(n)
                DibujarBarra(g, trama, inicioX, anchoBarra, tiempoSec, Color.FromArgb(148, 163, 184), usarEscalaLog, logMin, logMax, limiteYLineal, fuentePequena, brochaSecundaria);

                // Series 1..k: Metodos rapidos
                for (int mIdx = 0; mIdx < metodos.Count; mIdx++)
                {
                    string metodo = metodos[mIdx];
                    ResultadoBenchmarkBusqueda? item = null;
                    for (int i = 0; i < datos.Length; i++)
                    {
                        if (datos[i].CantidadElementos == n && datos[i].MetodoComparado == metodo)
                        {
                            item = datos[i];
                            break;
                        }
                    }

                    if (item == null)
                    {
                        continue;
                    }

                    float xBarra = inicioX + ((mIdx + 1) * (anchoBarra + separacion));
                    Color color = ObtenerColorMetodo(metodo);
                    DibujarBarra(g, trama, xBarra, anchoBarra, item.TiempoIndexadoMs, color, usarEscalaLog, logMin, logMax, limiteYLineal, fuentePequena, brochaTexto);
                }

                string lblN = FormatearN(n);
                SizeF tamN = g.MeasureString(lblN, fuenteEtiqueta);
                g.DrawString(lblN, fuenteEtiqueta, brochaSecundaria, centroGrupo - (tamN.Width / 2f), trama.Bottom + 3);
            }

            // Leyenda dinamica
            int ly = rect.Bottom - 14;
            int lx = trama.X + 4;
            DibujarItemLeyendaBarra(g, ref lx, ly, Color.FromArgb(148, 163, 184), "Secuencial O(n)", fuentePequena, brochaSecundaria);
            for (int mIdx = 0; mIdx < metodos.Count; mIdx++)
            {
                DibujarItemLeyendaBarra(g, ref lx, ly, ObtenerColorMetodo(metodos[mIdx]), AcortarNombreMetodo(metodos[mIdx]), fuentePequena, brochaTexto);
            }
        }

        private static void DibujarBarra(
            Graphics g,
            Rectangle trama,
            float x,
            float ancho,
            double valorMs,
            Color color,
            bool esLog,
            double logMin,
            double logMax,
            double limiteYLineal,
            Font fuentePequena,
            Brush brochaTexto)
        {
            double fraccion;
            if (esLog)
            {
                double valLog = Math.Log10(Math.Max(0.001, valorMs));
                fraccion = Math.Clamp((valLog - logMin) / (logMax - logMin), 0.02, 1.0);
            }
            else
            {
                fraccion = Math.Clamp(valorMs / limiteYLineal, 0.02, 1.0);
            }

            float alto = Math.Max(3f, (float)(fraccion * trama.Height));
            RectangleF barra = new RectangleF(x, trama.Bottom - alto, ancho, alto);

            using SolidBrush brocha = new SolidBrush(color);
            g.FillRectangle(brocha, barra);

            string texto = valorMs >= 10 ? $"{valorMs:F0}" : (valorMs >= 1 ? $"{valorMs:F1}" : $"{valorMs:F2}");
            SizeF tam = g.MeasureString(texto, fuentePequena);
            float tx = barra.X + ((barra.Width - tam.Width) / 2f);
            g.DrawString(texto, fuentePequena, brochaTexto, tx, Math.Max(trama.Top - 11, barra.Y - 13));
        }

        private static void DibujarItemLeyendaBarra(Graphics g, ref int x, int y, Color color, string texto, Font fuente, Brush brochaTexto)
        {
            using SolidBrush brocha = new SolidBrush(color);
            g.FillRectangle(brocha, x, y + 2, 10, 9);
            g.DrawString(texto, fuente, brochaTexto, x + 13, y);
            x += (int)g.MeasureString(texto, fuente).Width + 20;
        }

        private static Color ObtenerColorMetodo(string metodo)
        {
            if (metodo.Contains("hash", StringComparison.OrdinalIgnoreCase))
            {
                return Color.FromArgb(22, 160, 133);
            }
            if (metodo.Contains("ABB", StringComparison.OrdinalIgnoreCase) || metodo.Contains("Árbol", StringComparison.OrdinalIgnoreCase) || metodo.Contains("Arbol", StringComparison.OrdinalIgnoreCase))
            {
                return Color.FromArgb(217, 119, 6);
            }
            return Color.FromArgb(37, 99, 235);
        }

        private static string AcortarNombreMetodo(string metodo)
        {
            if (metodo.Contains("hash", StringComparison.OrdinalIgnoreCase))
            {
                return "Hash O(1)";
            }
            if (metodo.Contains("ABB", StringComparison.OrdinalIgnoreCase) || metodo.Contains("Árbol", StringComparison.OrdinalIgnoreCase) || metodo.Contains("Arbol", StringComparison.OrdinalIgnoreCase))
            {
                return "ABB O(log n)";
            }
            if (metodo.Contains("Binaria", StringComparison.OrdinalIgnoreCase))
            {
                return "Binaria O(log n)";
            }
            return metodo;
        }

        private static string FormatearN(int n)
        {
            return n >= 1000 ? $"{n / 1000}k" : n.ToString();
        }

        private static void DibujarEjesLineales(Graphics g, Rectangle trama, double limiteY, Font fuente, Brush brochaSecundaria)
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
                g.DrawString(etiqueta, fuente, brochaSecundaria, trama.Left - tam.Width - 5, y - (tam.Height / 2f));
            }

            g.DrawLine(plumaEje, trama.Left, trama.Top, trama.Left, trama.Bottom);
            g.DrawLine(plumaEje, trama.Left, trama.Bottom, trama.Right, trama.Bottom);
        }

        private static void DibujarEjesLogaritmicos(Graphics g, Rectangle trama, double logMin, double logMax, Font fuente, Brush brochaSecundaria)
        {
            using Pen plumaEje = new Pen(Color.FromArgb(180, 188, 196), 1.2f);
            using Pen plumaGuia = new Pen(Color.FromArgb(236, 239, 242), 1f);

            int expMin = (int)logMin;
            int expMax = (int)logMax;
            for (int exp = expMin; exp <= expMax; exp++)
            {
                double fraccion = (exp - logMin) / (logMax - logMin);
                float y = trama.Bottom - (float)(fraccion * trama.Height);
                g.DrawLine(plumaGuia, trama.Left, y, trama.Right, y);

                double valor = Math.Pow(10, exp);
                string etiqueta = valor >= 1 ? $"{valor:F0}" : valor.ToString("0.###");
                SizeF tam = g.MeasureString(etiqueta, fuente);
                g.DrawString(etiqueta, fuente, brochaSecundaria, trama.Left - tam.Width - 5, y - (tam.Height / 2f));
            }

            g.DrawLine(plumaEje, trama.Left, trama.Top, trama.Left, trama.Bottom);
            g.DrawLine(plumaEje, trama.Left, trama.Bottom, trama.Right, trama.Bottom);
        }
    }
}
