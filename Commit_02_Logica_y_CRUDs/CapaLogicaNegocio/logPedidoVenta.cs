using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logPedidoVenta
    {
        public const decimal VolumenMinimoToneladas = 1.00m;

        #region singleton
        private static readonly logPedidoVenta _instancia = new logPedidoVenta();
        public static logPedidoVenta Instancia
        {
            get { return logPedidoVenta._instancia; }
        }
        #endregion

        public List<entPedidoVenta> Listar()
        {
            return datPedidoVenta.Instancia.Listar();
        }

        public List<entDetallePedidoVenta> ListarDetalle(int idPedidoVenta)
        {
            if (idPedidoVenta <= 0)
                return new List<entDetallePedidoVenta>();
            return datPedidoVenta.Instancia.ListarDetalle(idPedidoVenta);
        }

        public void CalcularTotales(entPedidoVenta ent)
        {
            if (ent == null)
                return;

            int totalSacos = 0;
            decimal totalToneladas = 0m;
            decimal totalImporte = 0m;

            if (ent.Detalles != null)
            {
                foreach (entDetallePedidoVenta item in ent.Detalles)
                {
                    item.CantidadToneladas = Math.Round((item.CantidadSacos * item.PesoSacoKg) / 1000.00m, 2);
                    item.Subtotal = Math.Round(item.CantidadToneladas * item.PrecioPorTonelada, 2);
                    totalSacos += item.CantidadSacos;
                    totalToneladas += item.CantidadToneladas;
                    totalImporte += item.Subtotal;
                }
            }

            ent.CantidadTotalSacos = totalSacos;
            ent.VolumenTotalToneladas = Math.Round(totalToneladas, 2);
            ent.ImporteTotal = Math.Round(totalImporte, 2);
        }

        public string EvaluarMotivosRechazo(entPedidoVenta ent)
        {
            if (ent == null)
                return string.Empty;

            CalcularTotales(ent);

            List<string> motivos = new List<string>();
            if (ent.VolumenTotalToneladas < VolumenMinimoToneladas)
            {
                motivos.Add(string.Format(
                    "Volumen insuficiente ({0:N2} TM < {1:N2} TM mínimas requeridas).",
                    ent.VolumenTotalToneladas,
                    VolumenMinimoToneladas));
            }

            if (!ent.PlazoViable || ent.FechaLimiteEntrega.Date < DateTime.Today)
            {
                motivos.Add("El plazo límite de entrega es inviable frente a la programación de planta.");
            }

            return string.Join(" ", motivos);
        }

        public void ValidarRegistro(entPedidoVenta ent)
        {
            if (ent == null)
                throw new ArgumentException("Los datos del pedido de venta son obligatorios.");
            if (ent.IdCliente <= 0)
                throw new ArgumentException("Debe seleccionar un cliente activo.");
            if (ent.Detalles == null || ent.Detalles.Count == 0)
                throw new ArgumentException("Debe agregar al menos un producto balanceado al pedido.");
            if (ent.Detalles.GroupBy(d => d.IdProducto).Any(g => g.Count() > 1))
                throw new ArgumentException("No se permiten productos balanceados duplicados en el mismo pedido.");

            foreach (entDetallePedidoVenta item in ent.Detalles)
            {
                if (item.IdProducto <= 0)
                    throw new ArgumentException("Producto balanceado no válido en el detalle.");
                if (item.CantidadSacos <= 0)
                    throw new ArgumentException("La cantidad de sacos por producto debe ser mayor a cero.");
                if (item.PesoSacoKg <= 0 || item.PrecioPorTonelada <= 0)
                    throw new ArgumentException("El producto debe tener peso por saco y precio vigente mayor a cero.");
            }

            CalcularTotales(ent);

            if (ent.Detalles.Any(d => d.CantidadToneladas <= 0 || d.Subtotal <= 0))
                throw new ArgumentException("Cada ítem debe representar un peso mayor a 0.00 toneladas.");
            if (ent.ImporteTotal <= 0)
                throw new ArgumentException("El importe total del pedido debe ser mayor a cero.");
        }

        public bool Registrar(entPedidoVenta ent)
        {
            ValidarRegistro(ent);
            return datPedidoVenta.Instancia.Registrar(ent);
        }

        public bool Anular(int idPedidoVenta)
        {
            if (idPedidoVenta <= 0)
                throw new ArgumentException("Debe seleccionar un pedido de venta válido.");
            return datPedidoVenta.Instancia.Anular(idPedidoVenta);
        }
    }
}
