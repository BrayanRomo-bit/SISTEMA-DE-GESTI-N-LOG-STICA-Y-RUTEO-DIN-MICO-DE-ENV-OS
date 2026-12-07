namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class NodoDistribucion
    {
        public string Id { get; }
        public string Nombre { get; private set; }
        public TipoNodoLogistico Tipo { get; private set; }
        public int CodigoPostal { get; private set; }
        public float CoordenadaX { get; set; }
        public float CoordenadaY { get; set; }

        public NodoDistribucion(string id, string nombre, TipoNodoLogistico tipo, int codigoPostal, float coordenadaX, float coordenadaY)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("El identificador del nodo es obligatorio.", nameof(id));
            }
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre del nodo es obligatorio.", nameof(nombre));
            }
            if (codigoPostal < 1000 || codigoPostal > 99999)
            {
                throw new ArgumentOutOfRangeException(nameof(codigoPostal), "El codigo postal debe estar entre 1000 y 99999.");
            }

            Id = id.Trim().ToUpperInvariant();
            Nombre = nombre.Trim();
            Tipo = tipo;
            CodigoPostal = codigoPostal;
            CoordenadaX = coordenadaX;
            CoordenadaY = coordenadaY;
        }

        public void ActualizarDatos(string nombre, TipoNodoLogistico tipo, int codigoPostal)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ArgumentException("El nombre del nodo es obligatorio.", nameof(nombre));
            }
            if (codigoPostal < 1000 || codigoPostal > 99999)
            {
                throw new ArgumentOutOfRangeException(nameof(codigoPostal), "El codigo postal debe estar entre 1000 y 99999.");
            }

            Nombre = nombre.Trim();
            Tipo = tipo;
            CodigoPostal = codigoPostal;
        }

        public override string ToString()
        {
            return $"{Id} - {Nombre} ({Tipo})";
        }
    }
}
