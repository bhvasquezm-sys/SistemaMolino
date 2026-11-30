using System;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entOrdenFabricacion
    {
        public int IdOrdenFabricacion { get; set; }
        public string NumeroOrdenFab { get; set; }
        public int IdPedidoVenta { get; set; }
        public string NumeroPedido { get; set; }
        public string RazonSocialCliente { get; set; }
        public string Productos { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime FechaLimiteEntrega { get; set; }
        public decimal VolumenRequeridoToneladas { get; set; }
        public int CantidadTotalSacos { get; set; }
        public DateTime? FechaConfirmacionProduccion { get; set; }
        public string Observacion { get; set; }
        public string Estado { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} | PV: {1} | {2} ({3:N2} TM - {4})", NumeroOrdenFab, NumeroPedido, RazonSocialCliente, VolumenRequeridoToneladas, Estado);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }
    }
}
