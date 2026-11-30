using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entOrdenCompra
    {
        public int IdOrdenCompra { get; set; }
        public string NumeroOrden { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime? FechaEnvio { get; set; }
        public int IdProveedor { get; set; }
        public string RucProveedor { get; set; }
        public string RazonSocialProveedor { get; set; }
        public int IdFormaPago { get; set; }
        public string FormaPago { get; set; }
        public decimal ImporteTotal { get; set; }
        public string Observacion { get; set; }
        public string Estado { get; set; }

        [Browsable(false)]
        public List<entDetalleOrdenCompra> Detalles { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} - {1} ({2})", NumeroOrden, RazonSocialProveedor, Estado);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }

        public entOrdenCompra()
        {
            Detalles = new List<entDetalleOrdenCompra>();
        }
    }
}
