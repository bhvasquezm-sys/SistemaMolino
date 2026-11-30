using System;

namespace CapaEntidad
{
    public class entConsultaOrdenCompra
    {
        public int IdOrdenCompra { get; set; }
        public string NumeroOrden { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime? FechaEnvio { get; set; }
        public int IdProveedor { get; set; }
        public string RucProveedor { get; set; }
        public string RazonSocialProveedor { get; set; }
        public string FormaPago { get; set; }
        public decimal TotalToneladasSolicitadas { get; set; }
        public decimal TotalToneladasRecibidas { get; set; }
        public decimal ImporteTotal { get; set; }
        public string Estado { get; set; }
        public string Observacion { get; set; }
    }
}
