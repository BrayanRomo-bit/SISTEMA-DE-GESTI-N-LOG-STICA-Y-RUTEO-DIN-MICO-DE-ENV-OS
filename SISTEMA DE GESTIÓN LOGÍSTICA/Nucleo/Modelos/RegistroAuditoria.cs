using System;
using System.Collections.Generic;
using System.Text;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos

{
    /// <summary>Estados posibles de un pedido dentro del ciclo de despacho.</summary>
    public enum EstadoPedido
    {
        Registrado,
        EnCola,
        Asignado,
        EnRuta,
        Entregado,
        Cancelado
    }

    /// <summary>Tipos de operación que quedan registrados en la auditoría.</summary>
    public enum TipoOperacionAuditoria
    {
        Registro,
        Encolado,
        Desencolado,
        CambioEstado,
        Reversion,
        Cancelacion
    }

    /// <summary>
    /// Registro inmutable de una operación sobre un pedido.
    /// Guarda el estado previo para permitir la reversión.
    /// </summary>
    public sealed class RegistroAuditoria
    {
        public RegistroAuditoria(
            TipoOperacionAuditoria operacion,
            string numeroGuia,
            EstadoPedido estadoAnterior,
            EstadoPedido estadoNuevo,
            string descripcion)
        {
            if (string.IsNullOrWhiteSpace(numeroGuia))
                throw new ArgumentException("El número de guía es obligatorio.", nameof(numeroGuia));

            Operacion = operacion;
            NumeroGuia = numeroGuia;
            EstadoAnterior = estadoAnterior;
            EstadoNuevo = estadoNuevo;
            Descripcion = descripcion ?? string.Empty;
            InstanteUtc = DateTime.UtcNow;
        }

        public TipoOperacionAuditoria Operacion { get; }
        public string NumeroGuia { get; }
        public EstadoPedido EstadoAnterior { get; }
        public EstadoPedido EstadoNuevo { get; }
        public string Descripcion { get; }
        public DateTime InstanteUtc { get; }
    }
}

