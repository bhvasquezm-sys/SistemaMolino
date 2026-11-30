using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entNotaIngreso
    {
        public int IdNotaIngreso { get; set; }
        public string NumeroNotaIngreso { get; set; }
        public int IdOrdenCompra { get; set; }
        public string NumeroOrden { get; set; }
        public string RazonSocialProveedor { get; set; }
        public string GuiaProveedor { get; set; }
        public decimal PorcentajeHumedad { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string ObservacionRechazo { get; set; }
        public string Estado { get; set; }

        [Browsable(false)]
        public bool DiscrepanciaGuia { get; set; }

        [Browsable(false)]
        public List<entLoteMateriaPrima> Detalles { get; set; }

        public entNotaIngreso()
        {
            Detalles = new List<entLoteMateriaPrima>();
        }
    }
}
