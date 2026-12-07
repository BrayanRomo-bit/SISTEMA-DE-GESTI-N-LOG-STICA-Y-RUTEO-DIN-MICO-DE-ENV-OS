using System.Drawing.Drawing2D;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Visualizacion
{
    public sealed class RenderizadorGrafo
    {
        public void Dibujar(Graphics g, Rectangle area, IGrafoPonderado grafo, ResultadoDijkstra? resultadoRuta)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (area.Width < 40 || area.Height < 40 || grafo.CantidadNodos == 0)
            {
                return;
            }

            int margenX = 48;
            int margenY = 42;
            int anchoUtil = Math.Max(10, area.Width - (margenX * 2));
            int altoUtil = Math.Max(10, area.Height - (margenY * 2) - 24);

            NodoDistribucion[] nodos = grafo.ObtenerTodosLosNodos();
            AristaVial[] aristas = grafo.ObtenerTodasLasAristas();

            using Pen plumaArista = new Pen(Color.FromArgb(185, 193, 201), 1.6f);
            using Pen plumaRuta = new Pen(Color.FromArgb(44, 62, 80), 3.4f);
            using Font fuentePeso = new Font("Segoe UI", 8F, FontStyle.Regular);
            using Font fuenteNodo = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            using Font fuenteNombre = new Font("Segoe UI", 7.8F, FontStyle.Regular);
            using SolidBrush brochaTextoPeso = new SolidBrush(Color.FromArgb(90, 98, 106));
            using SolidBrush brochaFondoEtiqueta = new SolidBrush(Color.White);
            using SolidBrush brochaTextoOscuro = new SolidBrush(Color.FromArgb(33, 37, 41));
            using SolidBrush brochaTextoBlanco = new SolidBrush(Color.White);

            for (int i = 0; i < aristas.Length; i++)
            {
                AristaVial arista = aristas[i];
                if (string.CompareOrdinal(arista.IdOrigen, arista.IdDestino) > 0 && ExisteInversa(aristas, arista))
                {
                    continue;
                }

                NodoDistribucion? origen = grafo.BuscarNodo(arista.IdOrigen);
                NodoDistribucion? destino = grafo.BuscarNodo(arista.IdDestino);
                if (origen == null || destino == null)
                {
                    continue;
                }

                PointF p1 = MapearPunto(origen, margenX, margenY, anchoUtil, altoUtil);
                PointF p2 = MapearPunto(destino, margenX, margenY, anchoUtil, altoUtil);

                bool enRuta = PerteneceARuta(resultadoRuta, arista.IdOrigen, arista.IdDestino);
                g.DrawLine(enRuta ? plumaRuta : plumaArista, p1, p2);

                PointF medio = new PointF((p1.X + p2.X) / 2f, (p1.Y + p2.Y) / 2f);
                string etiquetaPeso = $"{arista.DistanciaKm:F0} km";
                SizeF tamTexto = g.MeasureString(etiquetaPeso, fuentePeso);
                RectangleF caja = new RectangleF(
                    medio.X - (tamTexto.Width / 2f) - 2,
                    medio.Y - (tamTexto.Height / 2f) - 1,
                    tamTexto.Width + 4,
                    tamTexto.Height + 2);

                g.FillRectangle(brochaFondoEtiqueta, caja);
                g.DrawString(etiquetaPeso, fuentePeso, enRuta ? brochaTextoOscuro : brochaTextoPeso, caja.X + 2, caja.Y + 1);
            }

            float radio = 20f;
            for (int i = 0; i < nodos.Length; i++)
            {
                NodoDistribucion nodo = nodos[i];
                PointF centro = MapearPunto(nodo, margenX, margenY, anchoUtil, altoUtil);
                bool destacado = NodoEnRuta(resultadoRuta, nodo.Id);

                Color colorRelleno = ObtenerColorNodo(nodo.Tipo, destacado);
                Color colorBorde = destacado ? Color.FromArgb(33, 37, 41) : Color.FromArgb(120, 130, 140);

                using SolidBrush brochaNodo = new SolidBrush(colorRelleno);
                using Pen plumaBorde = new Pen(colorBorde, destacado ? 2.4f : 1.4f);

                RectangleF circulo = new RectangleF(centro.X - radio, centro.Y - radio, radio * 2f, radio * 2f);
                g.FillEllipse(brochaNodo, circulo);
                g.DrawEllipse(plumaBorde, circulo);

                SizeF tamId = g.MeasureString(nodo.Id, fuenteNodo);
                SolidBrush brochaId = destacado || nodo.Tipo == TipoNodoLogistico.AlmacenCentral ? brochaTextoBlanco : brochaTextoOscuro;
                g.DrawString(nodo.Id, fuenteNodo, brochaId, centro.X - (tamId.Width / 2f), centro.Y - (tamId.Height / 2f));

                SizeF tamNombre = g.MeasureString(nodo.Nombre, fuenteNombre);
                g.DrawString(nodo.Nombre, fuenteNombre, brochaTextoOscuro, centro.X - (tamNombre.Width / 2f), centro.Y + radio + 3);
            }

            DibujarLeyenda(g, area, fuenteNombre, brochaTextoOscuro);
        }

        private static PointF MapearPunto(NodoDistribucion nodo, int margenX, int margenY, int anchoUtil, int altoUtil)
        {
            float xNorm = Math.Clamp(nodo.CoordenadaX, 0.05f, 0.95f);
            float yNorm = Math.Clamp(nodo.CoordenadaY, 0.05f, 0.95f);
            return new PointF(margenX + (xNorm * anchoUtil), margenY + (yNorm * altoUtil));
        }

        private static Color ObtenerColorNodo(TipoNodoLogistico tipo, bool destacado)
        {
            if (destacado)
            {
                return Color.FromArgb(52, 73, 94);
            }

            return tipo switch
            {
                TipoNodoLogistico.AlmacenCentral => Color.FromArgb(73, 80, 87),
                TipoNodoLogistico.CentroAcopio => Color.FromArgb(222, 226, 230),
                _ => Color.FromArgb(248, 249, 250)
            };
        }

        private static bool ExisteInversa(AristaVial[] aristas, AristaVial objetivo)
        {
            for (int i = 0; i < aristas.Length; i++)
            {
                if (string.Equals(aristas[i].IdOrigen, objetivo.IdDestino, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(aristas[i].IdDestino, objetivo.IdOrigen, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool PerteneceARuta(ResultadoDijkstra? resultado, string idA, string idB)
        {
            if (resultado == null || !resultado.EsAlcanzable || resultado.RutaNodos.Length < 2)
            {
                return false;
            }

            for (int i = 0; i < resultado.RutaNodos.Length - 1; i++)
            {
                string actual = resultado.RutaNodos[i];
                string siguiente = resultado.RutaNodos[i + 1];

                bool directo = string.Equals(actual, idA, StringComparison.OrdinalIgnoreCase) &&
                               string.Equals(siguiente, idB, StringComparison.OrdinalIgnoreCase);
                bool inverso = string.Equals(actual, idB, StringComparison.OrdinalIgnoreCase) &&
                               string.Equals(siguiente, idA, StringComparison.OrdinalIgnoreCase);

                if (directo || inverso)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool NodoEnRuta(ResultadoDijkstra? resultado, string idNodo)
        {
            if (resultado == null || !resultado.EsAlcanzable)
            {
                return false;
            }

            for (int i = 0; i < resultado.RutaNodos.Length; i++)
            {
                if (string.Equals(resultado.RutaNodos[i], idNodo, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static void DibujarLeyenda(Graphics g, Rectangle area, Font fuente, Brush brochaTexto)
        {
            int y = area.Height - 22;
            int x = 14;

            DibujarItemLeyenda(g, ref x, y, Color.FromArgb(73, 80, 87), "Almacen Central", fuente, brochaTexto);
            DibujarItemLeyenda(g, ref x, y, Color.FromArgb(222, 226, 230), "Centro Acopio", fuente, brochaTexto);
            DibujarItemLeyenda(g, ref x, y, Color.FromArgb(248, 249, 250), "Domicilio", fuente, brochaTexto);
            DibujarItemLeyenda(g, ref x, y, Color.FromArgb(52, 73, 94), "Ruta Optima Dijkstra", fuente, brochaTexto);
        }

        private static void DibujarItemLeyenda(Graphics g, ref int x, int y, Color color, string texto, Font fuente, Brush brochaTexto)
        {
            using SolidBrush brocha = new SolidBrush(color);
            using Pen borde = new Pen(Color.FromArgb(100, 110, 120), 1f);
            g.FillEllipse(brocha, x, y + 2, 10, 10);
            g.DrawEllipse(borde, x, y + 2, 10, 10);
            g.DrawString(texto, fuente, brochaTexto, x + 14, y);
            x += (int)g.MeasureString(texto, fuente).Width + 28;
        }
    }
}
