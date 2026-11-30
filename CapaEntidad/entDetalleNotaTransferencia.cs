using System;

namespace CapaEntidad
{
    public class entDetalleNotaTransferencia
    {
        public int IdDetalleNT { get; set; }
        public int IdNotaTransferencia { get; set; }
        public int IdLoteProducto { get; set; }
        public string CodigoLote { get; set; }
        public string CodigoProducto { get; set; }
        public string NombreProducto { get; set; }
        public int CantidadSacos { get; set; }
        public decimal PesoTotalToneladas { get; set; }
        public decimal TemperaturaPeletizado { get; set; }
    }
}
