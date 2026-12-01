using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logConsultas
    {
        #region singleton
        private static readonly logConsultas _instancia = new logConsultas();
        public static logConsultas Instancia
        {
            get { return logConsultas._instancia; }
        }
        #endregion

        public void ValidarRangoFechas(DateTime? fechaInicio, DateTime? fechaFin)
        {
            if (fechaInicio.HasValue && fechaFin.HasValue && fechaInicio.Value.Date > fechaFin.Value.Date)
            {
                throw new ArgumentException("La fecha inicial no puede ser posterior a la fecha final.");
            }
        }

        public string NormalizarFiltroTexto(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return null;

            string limpio = valor.Trim();
            if (string.Equals(limpio, "Todos", StringComparison.OrdinalIgnoreCase))
                return null;

            return limpio;
        }

        public int? NormalizarFiltroId(int? id)
        {
            return id.HasValue && id.Value > 0 ? id : null;
        }

        public List<entConsultaOrdenCompra> ConsultarOrdenesCompra(DateTime? fechaInicio, DateTime? fechaFin, int? idProveedor, string estado)
        {
            ValidarRangoFechas(fechaInicio, fechaFin);
            return datConsultas.Instancia.ConsultarOrdenesCompra(
                fechaInicio,
                fechaFin,
                NormalizarFiltroId(idProveedor),
                NormalizarFiltroTexto(estado));
        }

        public List<entConsultaExistenciaSilo> ConsultarExistenciasSilo(DateTime? fechaInicio, DateTime? fechaFin, int? idMateriaPrima, int? idSilo)
        {
            ValidarRangoFechas(fechaInicio, fechaFin);
            List<entConsultaExistenciaSilo> resultado = datConsultas.Instancia.ConsultarExistenciasSilo(
                NormalizarFiltroId(idMateriaPrima),
                NormalizarFiltroId(idSilo));

            if (fechaInicio.HasValue)
            {
                DateTime ini = fechaInicio.Value.Date;
                resultado = resultado.Where(x => x.FechaIngreso.Date >= ini).ToList();
            }
            if (fechaFin.HasValue)
            {
                DateTime fin = fechaFin.Value.Date;
                resultado = resultado.Where(x => x.FechaIngreso.Date <= fin).ToList();
            }

            return resultado
                .OrderBy(x => x.FechaIngreso)
                .ThenBy(x => x.IdLoteMP)
                .ToList();
        }

        public List<entConsultaMovimientoAlmacen> ConsultarMovimientosAlmacen(DateTime? fechaInicio, DateTime? fechaFin, string tipoMovimiento)
        {
            ValidarRangoFechas(fechaInicio, fechaFin);
            return datConsultas.Instancia.ConsultarMovimientosAlmacen(
                fechaInicio,
                fechaFin,
                NormalizarFiltroTexto(tipoMovimiento));
        }
    }
}