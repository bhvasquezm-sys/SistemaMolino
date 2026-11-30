using System;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entConstanciaInternamiento
    {
        public int IdConstancia { get; set; }
        public string NumeroConstancia { get; set; }
        public int IdNotaTransferencia { get; set; }
        public string NumeroNota { get; set; }
        public int IdUbicacion { get; set; }
        public string CodigoUbicacion { get; set; }
        public string Zona { get; set; }
        public string Pasillo { get; set; }
        public int CantidadSacos { get; set; }
        public DateTime FechaInternamiento { get; set; }
        public string Observacion { get; set; }
        public string Estado { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} | NT: {1} | {2} sacos ({3})", NumeroConstancia, NumeroNota, CantidadSacos, CodigoUbicacion);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }
    }
}
