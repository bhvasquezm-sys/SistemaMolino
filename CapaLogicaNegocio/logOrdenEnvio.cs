using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logOrdenEnvio
    {
        #region singleton
        private static readonly logOrdenEnvio _instancia = new logOrdenEnvio();
        public static logOrdenEnvio Instancia
        {
            get { return logOrdenEnvio._instancia; }
        }
        #endregion

        public List<entOrdenEnvio> Listar()
        {
            return datOrdenEnvio.Instancia.Listar();
        }

        public List<entPedidoVenta> ListarPedidosDisponiblesParaEnvio()
        {
            List<entPedidoVenta> pedidos = datPedidoVenta.Instancia.Listar();
            List<entOrdenEnvio> ordenesEnvio = datOrdenEnvio.Instancia.Listar();

            HashSet<int> pedidosYaProgramados = new HashSet<int>(
                ordenesEnvio
                    .Where(oe => oe.Estado == "CONFIRMADO" || oe.Estado == "EN_RUTA" || oe.Estado == "COMPLETADO")
                    .Select(oe => oe.IdPedidoVenta));

            return pedidos
                .Where(p => p.Estado == "CONFIRMADO" && !pedidosYaProgramados.Contains(p.IdPedidoVenta))
                .ToList();
        }

        public List<entConstanciaInternamiento> BuscarConstanciasValidasPorPedido(int idPedidoVenta, int sacosRequeridos)
        {
            List<entConstanciaInternamiento> resultado = new List<entConstanciaInternamiento>();
            if (idPedidoVenta <= 0)
                return resultado;

            List<entOrdenFabricacion> ordenesFab = datOrdenFabricacion.Instancia.Listar()
                .Where(o => o.IdPedidoVenta == idPedidoVenta && o.Estado != "ANULADO")
                .ToList();
            if (ordenesFab.Count == 0)
                return resultado;

            HashSet<int> idsOrdenFab = new HashSet<int>(ordenesFab.Select(o => o.IdOrdenFabricacion));
            HashSet<int> idsLotesPedido = new HashSet<int>(
                datLoteProducto.Instancia.Listar()
                    .Where(lp => idsOrdenFab.Contains(lp.IdOrdenFabricacion) && lp.Estado == "COMPLETADO")
                    .Select(lp => lp.IdLoteProducto));

            if (idsLotesPedido.Count == 0)
                return resultado;

            List<entConstanciaInternamiento> constanciasConfirmadas = datConstanciaInternamiento.Instancia.Listar()
                .Where(c => c.Estado == "CONFIRMADO" && c.CantidadSacos >= sacosRequeridos)
                .ToList();

            foreach (entConstanciaInternamiento ci in constanciasConfirmadas)
            {
                List<entDetalleNotaTransferencia> detallesNt = datNotaTransferencia.Instancia.ListarDetalle(ci.IdNotaTransferencia);
                if (detallesNt.Any(d => idsLotesPedido.Contains(d.IdLoteProducto)))
                {
                    resultado.Add(ci);
                }
            }

            return resultado;
        }

        public void ValidarEnvioAutorizado(entOrdenEnvio ent, decimal volumenPedidoToneladas, entUnidadVehicular unidad)
        {
            if (ent == null || ent.IdPedidoVenta <= 0)
                throw new ArgumentException("Debe seleccionar un pedido de venta autorizado.");
            if (!ent.IdConstancia.HasValue || ent.IdConstancia.Value <= 0)
                throw new ArgumentException("No existe una Constancia de Internamiento activa con lote completo en almacén.");
            if (!ent.IdTransportista.HasValue || ent.IdTransportista.Value <= 0)
                throw new ArgumentException("Debe seleccionar un transportista activo.");
            if (!ent.IdUnidadVehicular.HasValue || ent.IdUnidadVehicular.Value <= 0)
                throw new ArgumentException("Debe seleccionar una unidad vehicular del transportista.");
            if (unidad != null)
            {
                if (unidad.IdTransportista != ent.IdTransportista.Value)
                    throw new ArgumentException("La unidad vehicular seleccionada no pertenece al transportista.");
                if (unidad.CapacidadToneladas < volumenPedidoToneladas)
                {
                    throw new ArgumentException(string.Format(
                        "La capacidad vehicular ({0:N2} TM) es insuficiente para el volumen del pedido ({1:N2} TM).",
                        unidad.CapacidadToneladas,
                        volumenPedidoToneladas));
                }
            }
            if (ent.TarifaFlete <= 0)
                throw new ArgumentException("La tarifa de flete acordada debe ser mayor a cero.");
        }

        public void ValidarPostergacion(entOrdenEnvio ent)
        {
            if (ent == null || ent.IdPedidoVenta <= 0)
                throw new ArgumentException("Debe seleccionar un pedido de venta.");
            if (string.IsNullOrWhiteSpace(ent.MotivoPostergacion))
                throw new ArgumentException("Debe ingresar el motivo de postergación de la orden de envío.");
        }

        public bool Registrar(entOrdenEnvio ent, bool esPostergacion, decimal volumenPedidoToneladas = 0m, entUnidadVehicular unidad = null)
        {
            if (esPostergacion)
            {
                ValidarPostergacion(ent);
                ent.IdConstancia = null;
            }
            else
            {
                ValidarEnvioAutorizado(ent, volumenPedidoToneladas, unidad);
            }

            return datOrdenEnvio.Instancia.Registrar(ent);
        }

        public bool Anular(int idOrdenEnvio)
        {
            if (idOrdenEnvio <= 0)
                throw new ArgumentException("Debe seleccionar una orden de envío válida.");
            return datOrdenEnvio.Instancia.Anular(idOrdenEnvio);
        }
    }
}
