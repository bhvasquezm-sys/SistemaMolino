using System;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entSilo
    {
        public int IdSilo { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal CapacidadToneladas { get; set; }
        public decimal StockActualToneladas { get; set; }
        public decimal CapacidadDisponibleToneladas { get; set; }
        public string EstadoOperativo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} - {1} (Disp: {2:N2} TM)", Codigo, Nombre, CapacidadDisponibleToneladas);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }
    }
}
