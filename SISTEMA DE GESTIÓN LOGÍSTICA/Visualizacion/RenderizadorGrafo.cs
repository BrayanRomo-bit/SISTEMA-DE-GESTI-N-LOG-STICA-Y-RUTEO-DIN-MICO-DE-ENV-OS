using System.Drawing.Drawing2D;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Visualizacion
{
    public sealed class RenderizadorGrafo
    {
        private const int MargenX = 48;
        private const int MargenY = 42;
        private const float RadioNodo = 20f;

        public void Dibujar(Graphics g, Rectangle area, IGrafoPonderado grafo, ResultadoDijkstra? resultadoRuta)
        {
            Dibujar(g, area, grafo, resultadoRuta, null, null, null);
        }

        public void Dibujar(
            Graphics g,
            Rectangle area,
            IGrafoPonderado grafo,
            ResultadoDijkstra? resultadoRuta,
            VehiculoFlota[]? flota,
            string? idNodoSeleccionado,
            string? idNodoDestinoEdicion = null)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (area.Width < 40 || area.Height < 40 || grafo.CantidadNodos == 0)
            {
                return;
            }

            int anchoUtil = Math.Max(10, area.Width - (MargenX * 2));
            int altoUtil = Math.Max(10, area.Height - (MargenY * 2) - 26);

            NodoDistribucion[] nodos = grafo.ObtenerTodosLosNodos();
            AristaVial[] aristas = grafo.ObtenerTodasLasAristas();

            using Pen plumaArista = new Pen(Color.FromArgb(185, 193, 201), 1.6f);
            using Pen plumaRuta = new Pen(Color.FromArgb(44, 62, 80), 3.4f);
            using Pen plumaRutaPendienteCamion = new Pen(Color.FromArgb(52, 152, 219), 2.4f) { DashStyle = DashStyle.Dash };
            using Pen plumaRastroCamion = new Pen(Color.FromArgb(22, 160, 133), 4.0f);
            using Pen plumaSeleccion = new Pen(Color.FromArgb(37, 99, 235), 3.0f);
            using Pen plumaDestinoEdicion = new Pen(Color.FromArgb(217, 119, 6), 2.4f) { DashStyle = DashStyle.Dot };
            using Pen plumaVerticeRastro = new Pen(Color.FromArgb(22, 160, 133), 2.2f);
            using Font fuentePeso = new Font("Segoe UI", 8F, FontStyle.Regular);
            using Font fuenteNodo = new Font("Segoe UI", 8.2F, FontStyle.Bold);
            using Font fuenteNombre = new Font("Segoe UI", 7.8F, FontStyle.Regular);
            using Font fuenteCamion = new Font("Segoe UI", 7.2F, FontStyle.Bold);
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

                PointF p1 = MapearPunto(origen, MargenX, MargenY, anchoUtil, altoUtil);
                PointF p2 = MapearPunto(destino, MargenX, MargenY, anchoUtil, altoUtil);

                bool enRuta = PerteneceARuta(resultadoRuta, arista.IdOrigen, arista.IdDestino);
                bool enRutaCamion = AristaEnRutaCamion(flota, arista.IdOrigen, arista.IdDestino);
                bool enRastroCamion = AristaEnRastroCamion(flota, arista.IdOrigen, arista.IdDestino);

                if (enRuta)
                {
                    g.DrawLine(plumaRuta, p1, p2);
                }
                else
                {
                    g.DrawLine(plumaArista, p1, p2);
                }

                if (enRutaCamion)
                {
                    g.DrawLine(plumaRutaPendienteCamion, p1, p2);
                }
                if (enRastroCamion)
                {
                    g.DrawLine(plumaRastroCamion, p1, p2);
                }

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

            for (int i = 0; i < nodos.Length; i++)
            {
                NodoDistribucion nodo = nodos[i];
                PointF centro = MapearPunto(nodo, MargenX, MargenY, anchoUtil, altoUtil);
                bool destacado = NodoEnRuta(resultadoRuta, nodo.Id);
                bool visitadoPorCamion = NodoEnRastroCamion(flota, nodo.Id);
                bool seleccionado = !string.IsNullOrWhiteSpace(idNodoSeleccionado) &&
                                    string.Equals(nodo.Id, idNodoSeleccionado, StringComparison.OrdinalIgnoreCase);
                bool esDestinoEdicion = !string.IsNullOrWhiteSpace(idNodoDestinoEdicion) &&
                                        string.Equals(nodo.Id, idNodoDestinoEdicion, StringComparison.OrdinalIgnoreCase);

                if (seleccionado)
                {
                    float rSel = RadioNodo + 5f;
                    g.DrawEllipse(plumaSeleccion, centro.X - rSel, centro.Y - rSel, rSel * 2f, rSel * 2f);
                }
                else if (esDestinoEdicion)
                {
                    float rDest = RadioNodo + 4f;
                    g.DrawEllipse(plumaDestinoEdicion, centro.X - rDest, centro.Y - rDest, rDest * 2f, rDest * 2f);
                }

                if (visitadoPorCamion)
                {
                    float rRastro = RadioNodo + 2.5f;
                    g.DrawEllipse(plumaVerticeRastro, centro.X - rRastro, centro.Y - rRastro, rRastro * 2f, rRastro * 2f);
                }

                Color colorRelleno = ObtenerColorNodo(nodo.Tipo, destacado);
                Color colorBorde = destacado ? Color.FromArgb(33, 37, 41) : Color.FromArgb(120, 130, 140);

                using SolidBrush brochaNodo = new SolidBrush(colorRelleno);
                using Pen plumaBorde = new Pen(colorBorde, destacado ? 2.4f : 1.4f);

                RectangleF circulo = new RectangleF(centro.X - RadioNodo, centro.Y - RadioNodo, RadioNodo * 2f, RadioNodo * 2f);
                g.FillEllipse(brochaNodo, circulo);
                g.DrawEllipse(plumaBorde, circulo);

                SizeF tamId = g.MeasureString(nodo.Id, fuenteNodo);
                SolidBrush brochaId = destacado || nodo.Tipo == TipoNodoLogistico.AlmacenCentral ? brochaTextoBlanco : brochaTextoOscuro;
                g.DrawString(nodo.Id, fuenteNodo, brochaId, centro.X - (tamId.Width / 2f), centro.Y - (tamId.Height / 2f));

                SizeF tamNombre = g.MeasureString(nodo.Nombre, fuenteNombre);
                g.DrawString(nodo.Nombre, fuenteNombre, brochaTextoOscuro, centro.X - (tamNombre.Width / 2f), centro.Y + RadioNodo + 3);

                DibujarCamionesEnNodo(g, nodo.Id, centro, flota, fuenteCamion, brochaTextoBlanco);
            }

            DibujarLeyenda(g, area, fuenteNombre, brochaTextoOscuro);
        }

        public NodoDistribucion? ObtenerNodoEnPunto(Rectangle area, IGrafoPonderado grafo, Point punto)
        {
            if (area.Width < 40 || area.Height < 40 || grafo.CantidadNodos == 0)
            {
                return null;
            }

            int anchoUtil = Math.Max(10, area.Width - (MargenX * 2));
            int altoUtil = Math.Max(10, area.Height - (MargenY * 2) - 26);
            NodoDistribucion[] nodos = grafo.ObtenerTodosLosNodos();
            float radioImpacto = RadioNodo + 5f;

            for (int i = nodos.Length - 1; i >= 0; i--)
            {
                PointF centro = MapearPunto(nodos[i], MargenX, MargenY, anchoUtil, altoUtil);
                float dx = punto.X - centro.X;
                float dy = punto.Y - centro.Y;
                if ((dx * dx) + (dy * dy) <= radioImpacto * radioImpacto)
                {
                    return nodos[i];
                }
            }

            return null;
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

        private static void DibujarCamionesEnNodo(
            Graphics g,
            string idNodo,
            PointF centro,
            VehiculoFlota[]? flota,
            Font fuenteCamion,
            Brush brochaTextoBlanco)
        {
            if (flota == null || flota.Length == 0)
            {
                return;
            }

            int indice = 0;
            for (int i = 0; i < flota.Length; i++)
            {
                VehiculoFlota v = flota[i];
                if (!string.Equals(v.IdNodoActual, idNodo, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string etiqueta = v.TieneRutaActiva
                    ? $"{v.IdVehiculo} ({v.IndicePasoActual + 1}/{v.RutaVertices.Length})"
                    : v.IdVehiculo;

                SizeF tam = g.MeasureString(etiqueta, fuenteCamion);
                float x = centro.X + RadioNodo - 6f;
                float y = centro.Y - RadioNodo - 14f - (indice * 16f);
                RectangleF badge = new RectangleF(x, y, tam.Width + 6f, 14f);

                Color colorBadge = v.Estado switch
                {
                    EstadoVehiculo.EnRuta => Color.FromArgb(22, 160, 133),
                    EstadoVehiculo.EnReparacion => Color.FromArgb(217, 119, 6),
                    _ => Color.FromArgb(52, 73, 94)
                };

                using SolidBrush brochaBadge = new SolidBrush(colorBadge);
                g.FillRectangle(brochaBadge, badge);
                g.DrawString(etiqueta, fuenteCamion, brochaTextoBlanco, badge.X + 3f, badge.Y + 1f);
                indice++;
            }
        }

        private static bool AristaEnRastroCamion(VehiculoFlota[]? flota, string idA, string idB)
        {
            if (flota == null)
            {
                return false;
            }

            for (int v = 0; v < flota.Length; v++)
            {
                string[] rastro = flota[v].ObtenerRastroVertices();
                if (ContieneTramo(rastro, idA, idB))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool AristaEnRutaCamion(VehiculoFlota[]? flota, string idA, string idB)
        {
            if (flota == null)
            {
                return false;
            }

            for (int v = 0; v < flota.Length; v++)
            {
                if (flota[v].Estado != EstadoVehiculo.EnRuta)
                {
                    continue;
                }
                if (ContieneTramo(flota[v].RutaVertices, idA, idB))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool NodoEnRastroCamion(VehiculoFlota[]? flota, string idNodo)
        {
            if (flota == null)
            {
                return false;
            }

            for (int v = 0; v < flota.Length; v++)
            {
                string[] rastro = flota[v].ObtenerRastroVertices();
                if (rastro.Length < 2 && flota[v].Estado != EstadoVehiculo.EnRuta)
                {
                    continue;
                }

                for (int i = 0; i < rastro.Length; i++)
                {
                    if (string.Equals(rastro[i], idNodo, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool ContieneTramo(string[] secuencia, string idA, string idB)
        {
            if (secuencia.Length < 2)
            {
                return false;
            }

            for (int i = 0; i < secuencia.Length - 1; i++)
            {
                string actual = secuencia[i];
                string siguiente = secuencia[i + 1];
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

        private static void DibujarLeyenda(Graphics g, Rectangle area, Font fuente, Brush brochaTexto)
        {
            int y = area.Height - 22;
            int x = 12;

            DibujarItemLeyenda(g, ref x, y, Color.FromArgb(73, 80, 87), "Almacen", fuente, brochaTexto);
            DibujarItemLeyenda(g, ref x, y, Color.FromArgb(222, 226, 230), "Acopio", fuente, brochaTexto);
            DibujarItemLeyenda(g, ref x, y, Color.FromArgb(248, 249, 250), "Domicilio", fuente, brochaTexto);
            DibujarItemLeyenda(g, ref x, y, Color.FromArgb(52, 73, 94), "Dijkstra", fuente, brochaTexto);
            DibujarItemLeyenda(g, ref x, y, Color.FromArgb(22, 160, 133), "Rastro Camion", fuente, brochaTexto);
            DibujarItemLeyenda(g, ref x, y, Color.FromArgb(37, 99, 235), "Seleccion", fuente, brochaTexto);
        }

        private static void DibujarItemLeyenda(Graphics g, ref int x, int y, Color color, string texto, Font fuente, Brush brochaTexto)
        {
            using SolidBrush brocha = new SolidBrush(color);
            using Pen borde = new Pen(Color.FromArgb(100, 110, 120), 1f);
            g.FillEllipse(brocha, x, y + 2, 10, 10);
            g.DrawEllipse(borde, x, y + 2, 10, 10);
            g.DrawString(texto, fuente, brochaTexto, x + 13, y);
            x += (int)g.MeasureString(texto, fuente).Width + 20;
        }
    }
}
