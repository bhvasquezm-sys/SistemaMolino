using System;

namespace CapaEntidad
{
    public class entConsultaNotaTransferencia
    {
        public int IdNotaTransferencia { get; set; }
        public string NumeroNota { get; set; }
        public DateTime FechaEmision { get; set; }
        public string LotesIncluidos { get; set; }
        public int CantidadTotalSacos { get; set; }
        public string EstadoRecepcionAlmacen { get; set; }
        public string ObservacionAlmacen { get; set; }
        public DateTime? FechaRecepcionAlmacen { get; set; }
        public string Estado { get; set; }
        public string NumeroConstanciaInternamiento { get; set; }
    }
}
