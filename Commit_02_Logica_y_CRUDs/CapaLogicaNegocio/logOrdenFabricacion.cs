using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logOrdenFabricacion
    {
        #region singleton
        private static readonly logOrdenFabricacion _instancia = new logOrdenFabricacion();
        public static logOrdenFabricacion Instancia
        {
            get { return logOrdenFabricacion._instancia; }
        }
        #endregion

        public List<entOrdenFabricacion> Listar()
        {
            return datOrdenFabricacion.Instancia.Listar();
        }

        public List<entDetallePedidoVenta> ListarDetallePedido(int idPedidoVenta)
        {
            if (idPedidoVenta <= 0)
                return new List<entDetallePedidoVenta>();
            return datPedidoVenta.Instancia.ListarDetalle(idPedidoVenta);
        }

        public List<entPedidoVenta> ListarPedidosAutorizadosSinOrden()
        {
            List<entPedidoVenta> pedidos = datPedidoVenta.Instancia.Listar();
            List<entOrdenFabricacion> ordenes = datOrdenFabricacion.Instancia.Listar();

            HashSet<int> pedidosConOrdenActiva = new HashSet<int>(
                ordenes.Where(o => o.Estado != "ANULADO").Select(o => o.IdPedidoVenta));

            return pedidos
                .Where(p => p.Estado == "CONFIRMADO" && !pedidosConOrdenActiva.Contains(p.IdPedidoVenta))
                .ToList();
        }

        public bool Registrar(entOrdenFabricacion ent)
        {
            if (ent == null || ent.IdPedidoVenta <= 0)
                throw new ArgumentException("Debe seleccionar un pedido de venta autorizado en estado CONFIRMADO.");
            return datOrdenFabricacion.Instancia.Registrar(ent);
        }

        public bool ConfirmarRecepcion(int idOrdenFabricacion)
        {
            if (idOrdenFabricacion <= 0)
                throw new ArgumentException("Debe seleccionar una orden de fabricación válida.");
            return datOrdenFabricacion.Instancia.ConfirmarRecepcion(idOrdenFabricacion);
        }

        public bool Anular(int idOrdenFabricacion)
        {
            if (idOrdenFabricacion <= 0)
                throw new ArgumentException("Debe seleccionar una orden de fabricación válida.");
            return datOrdenFabricacion.Instancia.Anular(idOrdenFabricacion);
        }
    }
}
