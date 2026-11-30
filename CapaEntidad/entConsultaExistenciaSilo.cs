using System;

namespace CapaEntidad
{
    public class entConsultaExistenciaSilo
    {
        public int IdLoteMP { get; set; }
        public string CodigoLoteMP { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int DiasAntiguedad { get; set; }
        public int IdSilo { get; set; }
        public string CodigoSilo { get; set; }
        public string NombreSilo { get; set; }
        public string EstadoOperativo { get; set; }
        public decimal CapacidadSiloToneladas { get; set; }
        public decimal StockTotalSiloToneladas { get; set; }
        public int IdMateriaPrima { get; set; }
        public string CodigoMateriaPrima { get; set; }
        public string NombreMateriaPrima { get; set; }
        public decimal PorcentajeHumedad { get; set; }
        public decimal CantidadInicialToneladas { get; set; }
        public decimal SaldoDisponibleToneladas { get; set; }
        public string NumeroNotaIngreso { get; set; }
        public string GuiaProveedor { get; set; }
        public string Estado { get; set; }
    }
}
