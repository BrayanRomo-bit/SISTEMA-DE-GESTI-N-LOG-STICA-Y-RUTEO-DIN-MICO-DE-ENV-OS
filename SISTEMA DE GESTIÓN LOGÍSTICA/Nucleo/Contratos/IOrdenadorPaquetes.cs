using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos
{
    public interface IOrdenadorPaquetes
    {
        void Ordenar(PaqueteEnvio[] paquetes, CriterioOrdenamiento criterio, out long comparaciones, out long intercambios);
        bool EstaOrdenado(PaqueteEnvio[] paquetes, CriterioOrdenamiento criterio);
    }
}
