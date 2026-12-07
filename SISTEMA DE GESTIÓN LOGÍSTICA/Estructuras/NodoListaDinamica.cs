namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras
{
    public sealed class NodoListaDinamica<T>
    {
        public T Dato { get; set; }
        public NodoListaDinamica<T>? Siguiente { get; set; }

        public NodoListaDinamica(T dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}
