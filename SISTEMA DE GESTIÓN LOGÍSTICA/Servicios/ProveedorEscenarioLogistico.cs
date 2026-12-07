using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Servicios
{
    public sealed class ProveedorEscenarioLogistico
    {
        public void CargarRedInicial(IGrafoPonderado grafo)
        {
            if (grafo == null)
            {
                throw new ArgumentNullException(nameof(grafo));
            }

            grafo.Limpiar();

            grafo.AgregarNodo(new NodoDistribucion("ALM-01", "Almacen Central CDMX", TipoNodoLogistico.AlmacenCentral, 11000, 0.14f, 0.50f));
            grafo.AgregarNodo(new NodoDistribucion("ACO-01", "Centro Acopio Toluca", TipoNodoLogistico.CentroAcopio, 50000, 0.34f, 0.24f));
            grafo.AgregarNodo(new NodoDistribucion("ACO-02", "Centro Acopio Puebla", TipoNodoLogistico.CentroAcopio, 72000, 0.38f, 0.78f));
            grafo.AgregarNodo(new NodoDistribucion("ACO-03", "Centro Acopio Queretaro", TipoNodoLogistico.CentroAcopio, 76000, 0.58f, 0.36f));
            grafo.AgregarNodo(new NodoDistribucion("DOM-01", "Zona Norte Leon", TipoNodoLogistico.DomicilioEntrega, 37000, 0.78f, 0.20f));
            grafo.AgregarNodo(new NodoDistribucion("DOM-02", "Zona Occidente GDL", TipoNodoLogistico.DomicilioEntrega, 44100, 0.86f, 0.54f));
            grafo.AgregarNodo(new NodoDistribucion("DOM-03", "Zona Sur Veracruz", TipoNodoLogistico.DomicilioEntrega, 91700, 0.74f, 0.84f));

            grafo.AgregarArista(new AristaVial("ALM-01", "ACO-01", 65.0, 72.0, 110.0), true);
            grafo.AgregarArista(new AristaVial("ALM-01", "ACO-02", 132.0, 125.0, 198.0), true);
            grafo.AgregarArista(new AristaVial("ALM-01", "ACO-03", 215.0, 195.0, 290.0), true);
            grafo.AgregarArista(new AristaVial("ACO-01", "ACO-03", 178.0, 160.0, 235.0), true);
            grafo.AgregarArista(new AristaVial("ACO-01", "DOM-01", 310.0, 275.0, 410.0), true);
            grafo.AgregarArista(new AristaVial("ACO-02", "ACO-03", 285.0, 250.0, 340.0), true);
            grafo.AgregarArista(new AristaVial("ACO-02", "DOM-03", 274.0, 230.0, 315.0), true);
            grafo.AgregarArista(new AristaVial("ACO-03", "DOM-01", 172.0, 145.0, 210.0), true);
            grafo.AgregarArista(new AristaVial("ACO-03", "DOM-02", 345.0, 285.0, 460.0), true);
            grafo.AgregarArista(new AristaVial("DOM-01", "DOM-02", 220.0, 185.0, 295.0), true);
            grafo.AgregarArista(new AristaVial("ACO-03", "DOM-03", 490.0, 420.0, 520.0), true);
        }

        public void CargarFlotaInicial(GestorFlotaVehicular gestorFlota)
        {
            if (gestorFlota == null)
            {
                throw new ArgumentNullException(nameof(gestorFlota));
            }

            gestorFlota.Limpiar();
            gestorFlota.RegistrarVehiculo(new VehiculoFlota("VEH-01", "Sprinter Express", "MX-401-A", 800.0, 12.0, "ALM-01"));
            gestorFlota.RegistrarVehiculo(new VehiculoFlota("VEH-02", "Isuzu Elf 400", "MX-502-B", 1500.0, 22.0, "ALM-01"));
            gestorFlota.RegistrarVehiculo(new VehiculoFlota("VEH-03", "Freightliner M2", "MX-603-C", 3200.0, 40.0, "ACO-03"));
        }

        public void CargarLoteDespachoEjemplo(IColaPrioridadDespacho cola)
        {
            if (cola == null)
            {
                throw new ArgumentNullException(nameof(cola));
            }

            cola.Limpiar();
            cola.Encolar(new PaqueteEnvio("ENV-1001", 120.5, 1.8, 37000, NivelUrgencia.Express, "DOM-01"));
            cola.Encolar(new PaqueteEnvio("ENV-1002", 450.0, 5.2, 44100, NivelUrgencia.Express, "DOM-02"));
            cola.Encolar(new PaqueteEnvio("ENV-1003", 210.0, 3.1, 76000, NivelUrgencia.Prioritario, "ACO-03"));
            cola.Encolar(new PaqueteEnvio("ENV-1004", 680.0, 8.4, 91700, NivelUrgencia.Prioritario, "DOM-03"));
            cola.Encolar(new PaqueteEnvio("ENV-1005", 340.0, 4.0, 72000, NivelUrgencia.Estandar, "ACO-02"));
            cola.Encolar(new PaqueteEnvio("ENV-1006", 920.0, 11.5, 44100, NivelUrgencia.Estandar, "DOM-02"));
        }
    }
}
