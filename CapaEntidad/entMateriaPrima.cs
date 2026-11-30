using System;

namespace CapaEntidad
{
    public class entMateriaPrima
    {
        public int IdMateriaPrima { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string UnidadMedida { get; set; }
        public decimal StockMinimo { get; set; }
        public decimal StockActual { get; set; }
        public bool RequiereReposicion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }
    }
}
