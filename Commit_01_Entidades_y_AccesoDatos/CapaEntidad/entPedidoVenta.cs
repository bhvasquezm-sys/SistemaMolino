using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace CapaEntidad
{
    public class entPedidoVenta
    {
        public int IdPedidoVenta { get; set; }
        public string NumeroPedido { get; set; }
        public int IdCliente { get; set; }
        public string DocumentoCliente { get; set; }
        public string RazonSocialCliente { get; set; }
        public DateTime FechaPedido { get; set; }
        public DateTime FechaLimiteEntrega { get; set; }
        public int CantidadTotalSacos { get; set; }
        public decimal VolumenTotalToneladas { get; set; }
        public decimal ImporteTotal { get; set; }
        public string MotivoRechazo { get; set; }
        public string Estado { get; set; }

        [Browsable(false)]
        public bool PlazoViable { get; set; } = true;

        [Browsable(false)]
        public List<entDetallePedidoVenta> Detalles { get; set; }

        [Browsable(false)]
        public string DescripcionSelector
        {
            get
            {
                return string.Format("{0} - {1} ({2:N2} TM | {3} sacos)", NumeroPedido, RazonSocialCliente, VolumenTotalToneladas, CantidadTotalSacos);
            }
        }

        public override string ToString()
        {
            return DescripcionSelector;
        }

        public entPedidoVenta()
        {
            Detalles = new List<entDetallePedidoVenta>();
        }
    }
}
