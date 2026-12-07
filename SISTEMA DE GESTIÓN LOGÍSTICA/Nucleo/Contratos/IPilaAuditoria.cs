namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos
{
    public interface IPilaAuditoria
    {
        int Cantidad { get; }
        bool EstaVacia { get; }
        void Apilar(string registroTransaccion);
        string Desapilar();
        string VerCima();
        void Limpiar();
    }
}
