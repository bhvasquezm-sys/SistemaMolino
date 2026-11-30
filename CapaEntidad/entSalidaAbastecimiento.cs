using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entSalidaAbastecimiento
    {
        public int IdSalida { get; set; }
        public string NumeroSalida { get; set; }
        public int IdSolicitudMP { get; set; }
        public string NumeroSolicitud { get; set; }
        public string NumeroOrdenFab { get; set; }
        public DateTime FechaSalida { get; set; }
        public decimal TotalExtraidoToneladas { get; set; }
        public string ObservacionAlerta { get; set; }
        public string Estado { get; set; }

        [Browsable(false)]
        public List<entDetalleSalidaAbastecimiento> Detalles { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} | Sol: {1} | {2:N2} TM ({3})", NumeroSalida, NumeroSolicitud, TotalExtraidoToneladas, Estado);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }

        public entSalidaAbastecimiento()
        {
            Detalles = new List<entDetalleSalidaAbastecimiento>();
        }
    }
}
