using System;

namespace CapaEntidad
{
    public class entGuiaRemision
    {
        public int IdGuiaRemision { get; set; }
        public string NumeroGuia { get; set; }
        public int IdOrdenEnvio { get; set; }
        public string NumeroOrdenEnvio { get; set; }
        public string NumeroPedido { get; set; }
        public string RazonSocialCliente { get; set; }
        public string RazonSocialTransportista { get; set; }
        public string Placa { get; set; }
        public string PuntoPartida { get; set; }
        public string PuntoLlegada { get; set; }
        public int CantidadSacosGuia { get; set; }
        public int CantidadFisicaValidada { get; set; }
        public bool SalidaAutorizada { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime? FechaAutorizacionSalida { get; set; }
        public string CodigoCargoEntrega { get; set; }
        public DateTime? FechaCierreDespacho { get; set; }
        public string Estado { get; set; }
    }
}
