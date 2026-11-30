using System;

namespace CapaEntidad
{
    public class entConsultaPedidoVenta
    {
        public int IdPedidoVenta { get; set; }
        public string NumeroPedido { get; set; }
        public DateTime FechaPedido { get; set; }
        public DateTime FechaLimiteEntrega { get; set; }
        public int IdCliente { get; set; }
        public string DocumentoCliente { get; set; }
        public string RazonSocialCliente { get; set; }
        public string DetalleProductos { get; set; }
        public int CantidadTotalSacos { get; set; }
        public decimal VolumenTotalToneladas { get; set; }
        public decimal ImporteTotal { get; set; }
        public string Estado { get; set; }
        public string MotivoRechazo { get; set; }
        public int? IdOrdenFabricacion { get; set; }
        public string NumeroOrdenFab { get; set; }
        public string EstadoOrdenFabricacion { get; set; }
    }
}
