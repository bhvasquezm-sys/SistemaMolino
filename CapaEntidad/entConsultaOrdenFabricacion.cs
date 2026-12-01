using System;

namespace CapaEntidad
{
    public class entConsultaOrdenFabricacion
    {
        public int IdOrdenFabricacion { get; set; }
        public string NumeroOrdenFab { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime? FechaConfirmacionProduccion { get; set; }
        public DateTime FechaLimiteEntrega { get; set; }
        public int IdPedidoVenta { get; set; }
        public string NumeroPedido { get; set; }
        public string RazonSocialCliente { get; set; }
        public string ProductosRequeridos { get; set; }
        public int CantidadTotalSacos { get; set; }
        public decimal VolumenRequeridoToneladas { get; set; }
        public string Estado { get; set; }
        public string Observacion { get; set; }
    }
}
