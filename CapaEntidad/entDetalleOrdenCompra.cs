using System;

namespace CapaEntidad
{
    public class entDetalleOrdenCompra
    {
        public int IdDetalleOC { get; set; }
        public int IdOrdenCompra { get; set; }
        public int IdMateriaPrima { get; set; }
        public string CodigoMateriaPrima { get; set; }
        public string NombreMateriaPrima { get; set; }
        public string UnidadMedida { get; set; }
        public decimal CantidadToneladas { get; set; }
        public decimal CantidadRecibidaToneladas { get; set; }
        public decimal SaldoPendienteToneladas { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}
