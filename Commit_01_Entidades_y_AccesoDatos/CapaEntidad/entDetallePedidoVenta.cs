using System;

namespace CapaEntidad
{
    public class entDetallePedidoVenta
    {
        public int IdDetallePV { get; set; }
        public int IdPedidoVenta { get; set; }
        public int IdProducto { get; set; }
        public string CodigoProducto { get; set; }
        public string NombreProducto { get; set; }
        public string EtapaNutricional { get; set; }
        public int CantidadSacos { get; set; }
        public int PesoSacoKg { get; set; }
        public decimal CantidadToneladas { get; set; }
        public decimal PrecioPorTonelada { get; set; }
        public decimal Subtotal { get; set; }
    }
}
