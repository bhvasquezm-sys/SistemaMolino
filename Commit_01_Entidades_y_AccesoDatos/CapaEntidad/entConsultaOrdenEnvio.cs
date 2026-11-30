using System;

namespace CapaEntidad
{
    public class entConsultaOrdenEnvio
    {
        public int IdOrdenEnvio { get; set; }
        public string NumeroOrdenEnvio { get; set; }
        public DateTime FechaProgramacion { get; set; }
        public int IdPedidoVenta { get; set; }
        public string NumeroPedido { get; set; }
        public int IdCliente { get; set; }
        public string RazonSocialCliente { get; set; }
        public int? IdConstancia { get; set; }
        public string NumeroConstancia { get; set; }
        public int? CantidadSacos { get; set; }
        public int? IdTransportista { get; set; }
        public string RazonSocialTransportista { get; set; }
        public string PlacaVehiculo { get; set; }
        public decimal TarifaFlete { get; set; }
        public string EstadoOrdenEnvio { get; set; }
        public string MotivoPostergacion { get; set; }
        public string NumeroGuiaRemision { get; set; }
        public string EstadoDespacho { get; set; }
        public bool SalidaAutorizada { get; set; }
        public string CodigoCargoEntrega { get; set; }
    }
}
