using System;

namespace CapaEntidad
{
    public class entDetalleSolicitudMateriaPrima
    {
        public int IdDetalleSMP { get; set; }
        public int IdSolicitudMP { get; set; }
        public int IdMateriaPrima { get; set; }
        public string CodigoMateriaPrima { get; set; }
        public string NombreMateriaPrima { get; set; }
        public string UnidadMedida { get; set; }
        public decimal PorcentajeFormula { get; set; }
        public decimal CantidadRequeridaToneladas { get; set; }
        public decimal CantidadRequeridaKilogramos
        {
            get { return Math.Round(CantidadRequeridaToneladas * 1000m, 2); }
        }
    }
}
