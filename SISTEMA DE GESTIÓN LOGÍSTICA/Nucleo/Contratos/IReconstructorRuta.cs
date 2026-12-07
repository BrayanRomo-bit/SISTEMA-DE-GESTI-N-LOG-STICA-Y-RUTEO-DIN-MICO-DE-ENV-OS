namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos
{
    public interface IReconstructorRuta
    {
        string[] ReconstruirCamino(int indiceOrigen, int indiceDestino, int[] predecesores, string[] etiquetasNodos);
    }
}
