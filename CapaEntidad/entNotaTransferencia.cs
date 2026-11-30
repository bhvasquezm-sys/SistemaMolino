using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entNotaTransferencia
    {
        public int IdNotaTransferencia { get; set; }
        public string NumeroNota { get; set; }
        public DateTime FechaEmision { get; set; }
        public int CantidadTotalSacos { get; set; }
        public string EstadoRecepcionAlmacen { get; set; }
        public string ObservacionAlmacen { get; set; }
        public DateTime? FechaRecepcionAlmacen { get; set; }
        public string Estado { get; set; }

        [Browsable(false)]
        public List<entDetalleNotaTransferencia> Detalles { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} | {1} sacos ({2})", NumeroNota, CantidadTotalSacos, EstadoRecepcionAlmacen);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }

        public entNotaTransferencia()
        {
            Detalles = new List<entDetalleNotaTransferencia>();
        }
    }
}
