using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos
{
    public interface IAsignadorCarga
    {
        ResultadoAsignacion[] ProcesarColaDespacho(IColaPrioridadDespacho colaPrioridad, IPilaAuditoria? pilaAuditoria = null);
        ResultadoAsignacion AsignarPaqueteIndividual(PaqueteEnvio paquete, IPilaAuditoria? pilaAuditoria = null);
    }
}
