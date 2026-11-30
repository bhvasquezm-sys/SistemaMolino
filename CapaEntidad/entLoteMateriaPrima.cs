using System;

namespace CapaEntidad
{
    public class entLoteMateriaPrima
    {
        public int IdLoteMP { get; set; }
        public string CodigoLoteMP { get; set; }
        public int IdNotaIngreso { get; set; }
        public int IdMateriaPrima { get; set; }
        public string CodigoMateriaPrima { get; set; }
        public string NombreMateriaPrima { get; set; }
        public int IdSilo { get; set; }
        public string CodigoSilo { get; set; }
        public string NombreSilo { get; set; }
        public string GuiaProveedor { get; set; }
        public decimal PorcentajeHumedad { get; set; }
        public decimal CantidadToneladas { get; set; }
        public decimal SaldoDisponibleToneladas { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string Estado { get; set; }
    }
}
