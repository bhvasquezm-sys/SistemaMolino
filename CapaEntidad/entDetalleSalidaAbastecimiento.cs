using System;

namespace CapaEntidad
{
    public class entDetalleSalidaAbastecimiento
    {
        public int IdDetalleSalida { get; set; }
        public int IdSalida { get; set; }
        public int IdLoteMP { get; set; }
        public string CodigoLoteMP { get; set; }
        public DateTime FechaIngresoLote { get; set; }
        public int IdMateriaPrima { get; set; }
        public string CodigoMateriaPrima { get; set; }
        public string NombreMateriaPrima { get; set; }
        public int IdSilo { get; set; }
        public string CodigoSilo { get; set; }
        public string NombreSilo { get; set; }
        public decimal CantidadExtraidaToneladas { get; set; }
    }
}
