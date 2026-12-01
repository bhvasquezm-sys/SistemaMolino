using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entFormulaNutricional
    {
        public int IdFormula { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int IdProducto { get; set; }
        public string CodigoProducto { get; set; }
        public string NombreProducto { get; set; }
        public string EtapaNutricional { get; set; }
        public string Observacion { get; set; }
        public decimal SumaPorcentaje { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }

        [Browsable(false)]
        public List<entFormulaDetalle> Detalles { get; set; } = new List<entFormulaDetalle>();

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} - {1} ({2})", Codigo, Nombre, NombreProducto);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }
    }
}
