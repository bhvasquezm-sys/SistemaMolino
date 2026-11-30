using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logOrdenCompra
    {
        #region singleton
        private static readonly logOrdenCompra _instancia = new logOrdenCompra();
        public static logOrdenCompra Instancia
        {
            get { return logOrdenCompra._instancia; }
        }
        #endregion

        public List<entMateriaPrimaStockBajo> ListarStockBajo()
        {
            return datOrdenCompra.Instancia.ListarStockBajo();
        }

        public List<entOrdenCompra> Listar()
        {
            return datOrdenCompra.Instancia.Listar();
        }

        public List<entDetalleOrdenCompra> ListarDetalle(int idOrdenCompra)
        {
            if (idOrdenCompra <= 0)
                return new List<entDetalleOrdenCompra>();
            return datOrdenCompra.Instancia.ListarDetalle(idOrdenCompra);
        }

        public bool Registrar(entOrdenCompra ent)
        {
            ValidarRegistro(ent);
            return datOrdenCompra.Instancia.Registrar(ent);
        }

        public bool EnviarProveedor(int idOrdenCompra)
        {
            if (idOrdenCompra <= 0)
                throw new ArgumentException("Debe seleccionar una orden de compra válida.");
            return datOrdenCompra.Instancia.EnviarProveedor(idOrdenCompra);
        }

        public bool Anular(int idOrdenCompra)
        {
            if (idOrdenCompra <= 0)
                throw new ArgumentException("Debe seleccionar una orden de compra válida.");
            return datOrdenCompra.Instancia.Anular(idOrdenCompra);
        }

        public void ValidarRegistro(entOrdenCompra ent)
        {
            if (ent == null)
                throw new ArgumentException("Datos de orden de compra no válidos.");
            if (ent.IdProveedor <= 0)
                throw new ArgumentException("Debe seleccionar un proveedor activo.");
            if (ent.IdFormaPago <= 0)
                throw new ArgumentException("Debe seleccionar una forma de pago activa.");
            if (ent.Detalles == null || ent.Detalles.Count == 0)
                throw new ArgumentException("Debe agregar al menos una materia prima al detalle de la orden de compra.");

            if (ent.Detalles.GroupBy(d => d.IdMateriaPrima).Any(g => g.Count() > 1))
                throw new ArgumentException("No se permite repetir la misma materia prima en el detalle de la orden de compra.");

            decimal total = 0m;
            foreach (entDetalleOrdenCompra item in ent.Detalles)
            {
                if (item.IdMateriaPrima <= 0)
                    throw new ArgumentException("Materia prima no válida en el detalle.");
                if (item.CantidadToneladas <= 0)
                    throw new ArgumentException("La cantidad en toneladas de cada detalle debe ser mayor a cero.");
                if (item.PrecioUnitario <= 0)
                    throw new ArgumentException("El precio unitario de cada detalle debe ser mayor a cero.");

                item.Subtotal = Math.Round(item.CantidadToneladas * item.PrecioUnitario, 2);
                total += item.Subtotal;
            }
            ent.ImporteTotal = Math.Round(total, 2);
        }
    }
}
