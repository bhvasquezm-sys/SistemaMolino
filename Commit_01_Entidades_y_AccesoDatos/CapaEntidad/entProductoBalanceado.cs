using System;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entProductoBalanceado
    {
        public int IdProducto { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string EtapaNutricional { get; set; }
        public int PesoSacoKg { get; set; }
        public decimal PrecioPorTonelada { get; set; }
        public decimal PrecioPorSacoReferencial { get; set; }
        public int StockSacos { get; set; }
        public decimal StockToneladasEquivalente { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} - {1} ({2} Kg | S/ {3:N2}/TM)", Codigo, Nombre, PesoSacoKg, PrecioPorTonelada);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }
    }
}
