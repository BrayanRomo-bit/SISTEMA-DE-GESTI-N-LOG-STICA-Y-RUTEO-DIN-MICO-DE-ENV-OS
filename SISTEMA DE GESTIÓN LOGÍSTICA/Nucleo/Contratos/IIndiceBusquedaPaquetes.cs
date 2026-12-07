using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos
{
    public interface IIndiceBusquedaPaquetes
    {
        string NombreEstructura { get; }
        int Cantidad { get; }
        void Insertar(PaqueteEnvio paquete);
        bool Eliminar(string numeroGuia);
        PaqueteEnvio? Buscar(string numeroGuia, out long comparaciones);
        void Limpiar();
    }
}
