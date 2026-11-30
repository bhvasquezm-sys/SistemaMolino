using System;

namespace CapaEntidad
{
    public class entConsultaMovimientoAlmacen
    {
        public string TipoMovimiento { get; set; }
        public string NumeroDocumento { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public string DescripcionItem { get; set; }
        public string UbicacionOrigenDestino { get; set; }
        public decimal Cantidad { get; set; }
        public string Unidad { get; set; }
        public string DocumentoReferencia { get; set; }
        public string Estado { get; set; }
    }
}
