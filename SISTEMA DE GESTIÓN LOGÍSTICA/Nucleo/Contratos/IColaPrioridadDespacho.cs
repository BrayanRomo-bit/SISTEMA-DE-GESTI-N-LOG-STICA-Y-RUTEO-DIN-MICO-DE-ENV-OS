using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos
{
    public interface IColaPrioridadDespacho
    {
        int Cantidad { get; }
        bool EstaVacia { get; }
        void Encolar(PaqueteEnvio paquete);
        PaqueteEnvio Desencolar();
        PaqueteEnvio VerFrente();
        void Limpiar();
    }
}
