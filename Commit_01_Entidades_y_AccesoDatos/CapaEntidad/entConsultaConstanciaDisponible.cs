using System;

namespace CapaEntidad
{
    public class entConsultaConstanciaDisponible
    {
        public int IdConstancia { get; set; }
        public string NumeroConstancia { get; set; }
        public DateTime FechaInternamiento { get; set; }
        public int IdPedidoVenta { get; set; }
        public string NumeroPedido { get; set; }
        public DateTime FechaLimiteEntrega { get; set; }
        public int IdCliente { get; set; }
        public string RazonSocialCliente { get; set; }
        public string DireccionEntrega { get; set; }
        public string ProductosInternados { get; set; }
        public int CantidadSacos { get; set; }
        public int SacosRequeridosPedido { get; set; }
        public decimal VolumenTotalToneladas { get; set; }
        public bool LoteCompletoParaEnvio { get; set; }
        public string CodigoUbicacion { get; set; }
        public string Zona { get; set; }
        public string Pasillo { get; set; }
        public string NumeroNotaTransferencia { get; set; }
    }
}
