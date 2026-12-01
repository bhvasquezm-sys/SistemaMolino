using System;

namespace CapaEntidad
{
    public class entConsumoInsumoLote
    {
        public int IdConsumoLote { get; set; }
        public int IdLoteProducto { get; set; }
        public int IdDetalleSalida { get; set; }
        public int IdLoteMP { get; set; }
        public string CodigoLoteMP { get; set; }
        public string GuiaProveedor { get; set; }
        public DateTime FechaIngresoGrano { get; set; }
        public int IdMateriaPrima { get; set; }
        public string NombreMateriaPrima { get; set; }
        public decimal CantidadConsumidaToneladas { get; set; }
    }
}
