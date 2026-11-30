using System;

namespace CapaEntidad
{
    public class entTransportista
    {
        public int IdTransportista { get; set; }
        public string Ruc { get; set; }
        public string RazonSocial { get; set; }
        public string LicenciaConducir { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Estado { get; set; }
    }
}
