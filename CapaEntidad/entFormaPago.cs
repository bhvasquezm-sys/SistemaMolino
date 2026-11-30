using System;

namespace CapaEntidad
{
    public class entFormaPago
    {
        public int IdFormaPago { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public int DiasCredito { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }
    }
}
