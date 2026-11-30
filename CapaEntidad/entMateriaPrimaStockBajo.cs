using System;

namespace CapaEntidad
{
    public class entMateriaPrimaStockBajo
    {
        public int IdMateriaPrima { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string UnidadMedida { get; set; }
        public decimal StockMinimo { get; set; }
        public decimal StockActual { get; set; }
        public decimal DeficitToneladas { get; set; }
    }
}
