using System;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos
{
    /// <summary>
    /// Contrato de la pila de auditoría. Registra operaciones sobre pedidos
    /// en orden LIFO para poder revertir el último cambio de estado.
    /// </summary>
    public interface IPilaAuditoria : IDisposable
    {
        /// <summary>Número de registros almacenados.</summary>
        int Cantidad { get; }

        /// <summary>Indica si la pila no tiene registros.</summary>
        bool EstaVacia { get; }

        /// <summary>Apila un registro de auditoría. O(1).</summary>
        void Registrar(RegistroAuditoria registro);

        /// <summary>Retira y devuelve el registro más reciente. O(1).</summary>
        RegistroAuditoria Deshacer();

        /// <summary>Devuelve el registro más reciente sin retirarlo. O(1).</summary>
        RegistroAuditoria VerCima();

        /// <summary>Devuelve todos los registros, del más reciente al más antiguo, sin retirarlos. O(n).</summary>
        RegistroAuditoria[] ObtenerHistorial();
    }
}