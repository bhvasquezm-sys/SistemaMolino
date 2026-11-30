using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entSolicitudMateriaPrima
    {
        public int IdSolicitudMP { get; set; }
        public string NumeroSolicitud { get; set; }
        public int IdOrdenFabricacion { get; set; }
        public string NumeroOrdenFab { get; set; }
        public int IdFormula { get; set; }
        public string CodigoFormula { get; set; }
        public string NombreFormula { get; set; }
        public string NombreProducto { get; set; }
        public bool EsComplementaria { get; set; }
        public decimal VolumenObjetivoToneladas { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public string Observacion { get; set; }
        public string Estado { get; set; }

        [Browsable(false)]
        public List<entDetalleSolicitudMateriaPrima> Detalles { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} | OF: {1} | {2} ({3:N2} TM)", NumeroSolicitud, NumeroOrdenFab, NombreProducto, VolumenObjetivoToneladas);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }

        public entSolicitudMateriaPrima()
        {
            Detalles = new List<entDetalleSolicitudMateriaPrima>();
        }
    }
}
