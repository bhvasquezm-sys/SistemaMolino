using System;

namespace CapaEntidad
{
    public class entConsultaLoteProducto
    {
        public int IdLoteProducto { get; set; }
        public string CodigoLote { get; set; }
        public DateTime FechaElaboracion { get; set; }
        public int IdProducto { get; set; }
        public string CodigoProducto { get; set; }
        public string NombreProducto { get; set; }
        public string EtapaNutricional { get; set; }
        public string NumeroOrdenFab { get; set; }
        public string NumeroPedido { get; set; }
        public string OperarioResponsable { get; set; }
        public bool InsumosCompletos { get; set; }
        public decimal TemperaturaPeletizado { get; set; }
        public int CantidadSacos { get; set; }
        public decimal PesoTotalToneladas { get; set; }
        public string TrazabilidadLotesInsumos { get; set; }
        public string Estado { get; set; }
    }
}
