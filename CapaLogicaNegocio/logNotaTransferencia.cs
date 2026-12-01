using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logNotaTransferencia
    {
        #region singleton
        private static readonly logNotaTransferencia _instancia = new logNotaTransferencia();
        public static logNotaTransferencia Instancia
        {
            get { return logNotaTransferencia._instancia; }
        }
        #endregion

        public List<entNotaTransferencia> Listar()
        {
            return datNotaTransferencia.Instancia.Listar();
        }

        public List<entDetalleNotaTransferencia> ListarDetalle(int idNotaTransferencia)
        {
            if (idNotaTransferencia <= 0)
                return new List<entDetalleNotaTransferencia>();
            return datNotaTransferencia.Instancia.ListarDetalle(idNotaTransferencia);
        }

        public List<entLoteProducto> ListarLotesDisponibles()
        {
            HashSet<int> lotesYaTransferidos = new HashSet<int>();
            foreach (entNotaTransferencia nt in datNotaTransferencia.Instancia.Listar().Where(n => n.Estado != "ANULADO"))
            {
                foreach (entDetalleNotaTransferencia det in datNotaTransferencia.Instancia.ListarDetalle(nt.IdNotaTransferencia))
                {
                    lotesYaTransferidos.Add(det.IdLoteProducto);
                }
            }

            return datLoteProducto.Instancia.Listar()
                .Where(lp => lp.Estado == "COMPLETADO" && !lotesYaTransferidos.Contains(lp.IdLoteProducto))
                .ToList();
        }

        public void ValidarAgrupacionParcial(List<entLoteProducto> lotesSeleccionados)
        {
            if (lotesSeleccionados == null || lotesSeleccionados.Count == 0)
                throw new ArgumentException("Debe agrupar al menos un lote de producto elaborado cerrado.");

            if (lotesSeleccionados.GroupBy(l => l.IdLoteProducto).Any(g => g.Count() > 1))
                throw new ArgumentException("No se permiten lotes de producto duplicados en la misma nota de transferencia.");

            if (lotesSeleccionados.Any(l => l.Estado != "COMPLETADO" || l.CantidadSacos <= 0))
                throw new ArgumentException("Todos los lotes incluidos deben encontrarse en estado COMPLETADO con cantidad de sacos válida.");

            if (lotesSeleccionados.Select(l => l.IdOrdenFabricacion).Distinct().Count() > 1)
                throw new ArgumentException("Todos los lotes agrupados en una Nota de Transferencia deben pertenecer a la misma Orden de Fabricación.");
        }

        public void ValidarAgrupacionLotes(List<entLoteProducto> lotesSeleccionados)
        {
            ValidarAgrupacionParcial(lotesSeleccionados);

            int idOrdenFab = lotesSeleccionados[0].IdOrdenFabricacion;
            entOrdenFabricacion ordenFab = datOrdenFabricacion.Instancia.Listar()
                .FirstOrDefault(o => o.IdOrdenFabricacion == idOrdenFab);

            if (ordenFab != null)
            {
                int totalSacosAgrupados = lotesSeleccionados.Sum(l => l.CantidadSacos);
                if (totalSacosAgrupados != ordenFab.CantidadTotalSacos)
                {
                    throw new ArgumentException(string.Format(
                        "La Nota de Transferencia debe agrupar la totalidad de sacos de la Orden de Fabricación ({0} sacos requeridos vs. {1} sacos agrupados).",
                        ordenFab.CantidadTotalSacos,
                        totalSacosAgrupados));
                }
            }
        }

        public bool Registrar(entNotaTransferencia ent, List<entLoteProducto> lotesSeleccionados)
        {
            if (ent == null)
                throw new ArgumentException("Datos de nota de transferencia no válidos.");

            ValidarAgrupacionLotes(lotesSeleccionados);

            ent.Detalles = lotesSeleccionados.Select(l => new entDetalleNotaTransferencia
            {
                IdLoteProducto = l.IdLoteProducto,
                CantidadSacos = l.CantidadSacos
            }).ToList();

            return datNotaTransferencia.Instancia.Registrar(ent);
        }

        public bool ValidarRecepcion(int idNotaTransferencia, bool conforme, string observacionAlmacen)
        {
            if (idNotaTransferencia <= 0)
                throw new ArgumentException("Debe seleccionar una nota de transferencia válida.");
            if (!conforme && string.IsNullOrWhiteSpace(observacionAlmacen))
                throw new ArgumentException("Al registrar disconformidad de recepción, debe indicar obligatoriamente la observación de Almacén.");

            return datNotaTransferencia.Instancia.ValidarRecepcion(idNotaTransferencia, conforme, observacionAlmacen);
        }

        public bool Anular(int idNotaTransferencia)
        {
            if (idNotaTransferencia <= 0)
                throw new ArgumentException("Debe seleccionar una nota de transferencia válida.");
            return datNotaTransferencia.Instancia.Anular(idNotaTransferencia);
        }
    }
}
