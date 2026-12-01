using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logSolicitudMateriaPrima
    {
        #region singleton
        private static readonly logSolicitudMateriaPrima _instancia = new logSolicitudMateriaPrima();
        public static logSolicitudMateriaPrima Instancia
        {
            get { return logSolicitudMateriaPrima._instancia; }
        }
        #endregion

        public List<entSolicitudMateriaPrima> Listar()
        {
            return datSolicitudMateriaPrima.Instancia.Listar();
        }

        public List<entDetalleSolicitudMateriaPrima> ListarDetalle(int idSolicitudMP)
        {
            if (idSolicitudMP <= 0)
                return new List<entDetalleSolicitudMateriaPrima>();
            return datSolicitudMateriaPrima.Instancia.ListarDetalle(idSolicitudMP);
        }

        public List<entOrdenFabricacion> ListarOrdenesConfirmadas()
        {
            return datOrdenFabricacion.Instancia.Listar()
                .Where(o => (o.Estado == "CONFIRMADO" || o.Estado == "EN_PROCESO") && o.FechaConfirmacionProduccion.HasValue)
                .ToList();
        }

        public List<entFormulaNutricional> ListarFormulasVigentesDeOrden(entOrdenFabricacion orden)
        {
            if (orden == null || orden.IdPedidoVenta <= 0)
                return new List<entFormulaNutricional>();

            List<entDetallePedidoVenta> detallesPedido = datPedidoVenta.Instancia.ListarDetalle(orden.IdPedidoVenta);
            HashSet<int> idsProducto = new HashSet<int>(detallesPedido.Select(d => d.IdProducto));

            return datFormulaNutricional.Instancia.Listar(false)
                .Where(f => idsProducto.Contains(f.IdProducto))
                .ToList();
        }

        public List<entDetalleSolicitudMateriaPrima> CalcularDosificacionPrevia(int idOrdenFabricacion, int idFormula, out decimal volumenObjetivo)
        {
            volumenObjetivo = 0m;
            if (idOrdenFabricacion <= 0 || idFormula <= 0)
                throw new ArgumentException("Debe seleccionar una orden de fabricación y una fórmula nutricional vigente.");

            entOrdenFabricacion orden = datOrdenFabricacion.Instancia.Listar()
                .FirstOrDefault(o => o.IdOrdenFabricacion == idOrdenFabricacion);
            if (orden == null)
                throw new ArgumentException("La orden de fabricación seleccionada no existe.");

            entFormulaNutricional formula = datFormulaNutricional.Instancia.Listar(false)
                .FirstOrDefault(f => f.IdFormula == idFormula);
            if (formula == null)
                throw new ArgumentException("La fórmula nutricional seleccionada no existe o está inhabilitada.");

            entDetallePedidoVenta detalleProd = datPedidoVenta.Instancia.ListarDetalle(orden.IdPedidoVenta)
                .FirstOrDefault(d => d.IdProducto == formula.IdProducto);
            if (detalleProd == null)
                throw new ArgumentException("La fórmula seleccionada no corresponde a ningún producto del pedido de la orden.");

            volumenObjetivo = detalleProd.CantidadToneladas;
            List<entFormulaDetalle> detallesFormula = datFormulaNutricional.Instancia.ListarDetalle(idFormula);
            return CalcularDosificacionFormula(volumenObjetivo, detallesFormula);
        }

        public List<entDetalleSolicitudMateriaPrima> CalcularDosificacionFormula(decimal volumenProductoToneladas, List<entFormulaDetalle> detallesFormula)
        {
            if (volumenProductoToneladas <= 0)
                throw new ArgumentException("El volumen objetivo en toneladas debe ser mayor a cero.");
            if (detallesFormula == null)
                throw new ArgumentException("La fórmula nutricional no tiene insumos configurados.");

            List<entFormulaDetalle> activos = detallesFormula.Where(d => d.Estado).ToList();
            if (activos.Count == 0)
                throw new ArgumentException("La fórmula nutricional no tiene insumos activos para dosificar.");

            List<entDetalleSolicitudMateriaPrima> resultado = new List<entDetalleSolicitudMateriaPrima>();
            foreach (entFormulaDetalle fd in activos)
            {
                decimal requeridoTm = Math.Round((volumenProductoToneladas * fd.Porcentaje) / 100.00m, 2);
                resultado.Add(new entDetalleSolicitudMateriaPrima
                {
                    IdMateriaPrima = fd.IdMateriaPrima,
                    CodigoMateriaPrima = fd.CodigoMateriaPrima,
                    NombreMateriaPrima = fd.NombreMateriaPrima,
                    UnidadMedida = fd.UnidadMedida,
                    PorcentajeFormula = fd.Porcentaje,
                    CantidadRequeridaToneladas = requeridoTm
                });
            }

            decimal diferenciaRedondeo = volumenProductoToneladas - resultado.Sum(r => r.CantidadRequeridaToneladas);
            if (diferenciaRedondeo != 0.00m)
            {
                entDetalleSolicitudMateriaPrima mayor = resultado
                    .OrderByDescending(r => r.PorcentajeFormula)
                    .ThenBy(r => r.IdMateriaPrima)
                    .First();
                mayor.CantidadRequeridaToneladas += diferenciaRedondeo;
            }

            return resultado
                .OrderByDescending(r => r.PorcentajeFormula)
                .ThenBy(r => r.IdMateriaPrima)
                .ToList();
        }

        public void ValidarRegistro(entSolicitudMateriaPrima ent)
        {
            if (ent == null || ent.IdOrdenFabricacion <= 0)
                throw new ArgumentException("Debe seleccionar una orden de fabricación confirmada.");
            if (ent.IdFormula <= 0)
                throw new ArgumentException("Debe seleccionar una fórmula nutricional vigente.");

            if (ent.EsComplementaria)
            {
                if (ent.Detalles == null || ent.Detalles.Count == 0)
                    throw new ArgumentException("Una solicitud complementaria requiere especificar al menos una materia prima faltante.");
                if (ent.Detalles.GroupBy(d => d.IdMateriaPrima).Any(g => g.Count() > 1))
                    throw new ArgumentException("No se permite repetir insumos en la solicitud complementaria.");
                if (ent.Detalles.Any(d => d.IdMateriaPrima <= 0 || d.CantidadRequeridaToneladas <= 0))
                    throw new ArgumentException("Cada insumo complementario debe tener cantidad en toneladas mayor a cero.");
            }
        }

        public bool Registrar(entSolicitudMateriaPrima ent)
        {
            ValidarRegistro(ent);
            return datSolicitudMateriaPrima.Instancia.Registrar(ent);
        }

        public bool Anular(int idSolicitudMP)
        {
            if (idSolicitudMP <= 0)
                throw new ArgumentException("Debe seleccionar una solicitud de materia prima válida.");
            return datSolicitudMateriaPrima.Instancia.Anular(idSolicitudMP);
        }
    }
}
