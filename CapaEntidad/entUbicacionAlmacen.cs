using System;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entUbicacionAlmacen
    {
        public int IdUbicacion { get; set; }
        public string Codigo { get; set; }
        public string Zona { get; set; }
        public string Pasillo { get; set; }
        public int CapacidadSacos { get; set; }
        public int SacosOcupados { get; set; }
        public int SacosDisponibles { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} - {1} / {2} (Disp: {3} sacos)", Codigo, Zona, Pasillo, SacosDisponibles);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }
    }
}
