using System;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    /// <summary>
    /// Cliente destinatario de uno o más pedidos.
    /// Solo guarda los datos necesarios para el despacho: identificador, nombre y código postal.
    /// No guarda teléfono, correo ni domicilio completo (minimización de datos, LFPDPPP).
    /// </summary>
    public sealed class Cliente
    {
        public Cliente(string idCliente, string nombreCompleto, int codigoPostal)
        {
            if (string.IsNullOrWhiteSpace(idCliente))
                throw new ArgumentException("El identificador del cliente es obligatorio.", nameof(idCliente));

            if (string.IsNullOrWhiteSpace(nombreCompleto))
                throw new ArgumentException("El nombre del cliente es obligatorio.", nameof(nombreCompleto));

            if (codigoPostal < 1000 || codigoPostal > 99999)
                throw new ArgumentOutOfRangeException(nameof(codigoPostal), codigoPostal, "El código postal debe tener entre 4 y 5 dígitos.");

            IdCliente = idCliente;
            NombreCompleto = nombreCompleto;
            CodigoPostal = codigoPostal;
        }

        public string IdCliente { get; }
        public string NombreCompleto { get; }
        public int CodigoPostal { get; }
    }
}