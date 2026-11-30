using System;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entOrdenEnvio
    {
        public int IdOrdenEnvio { get; set; }
        public string NumeroOrdenEnvio { get; set; }
        public int IdPedidoVenta { get; set; }
        public string NumeroPedido { get; set; }
        public string RazonSocialCliente { get; set; }
        public int? IdConstancia { get; set; }
        public string NumeroConstancia { get; set; }
        public int? CantidadSacos { get; set; }
        public int? IdTransportista { get; set; }
        public string RazonSocialTransportista { get; set; }
        public int? IdUnidadVehicular { get; set; }
        public string Placa { get; set; }
        public decimal TarifaFlete { get; set; }
        public DateTime FechaProgramacion { get; set; }
        public string MotivoPostergacion { get; set; }
        public string Estado { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                string sacos = CantidadSacos.HasValue ? CantidadSacos.Value + " sacos" : "Sin constancia";
                return string.Format("{0} | {1} | {2} ({3})", NumeroOrdenEnvio, RazonSocialCliente, sacos, Estado);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }
    }
}
