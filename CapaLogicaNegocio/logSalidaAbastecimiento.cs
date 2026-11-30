using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logSalidaAbastecimiento
    {
        #region singleton
        private static readonly logSalidaAbastecimiento _instancia = new logSalidaAbastecimiento();
        public static logSalidaAbastecimiento Instancia
        {
            get { return logSalidaAbastecimiento._instancia; }
        }
        #endregion

        public List<entSolicitudMateriaPrima> ListarSolicitudesPendientes()
        {
            return datSalidaAbastecimiento.Instancia.ListarSolicitudes()
                .Where(s => s.Estado == "PENDIENTE" || s.Estado == "SIN_STOCK")
                .ToList();
        }

        public List<entDetalleSolicitudMateriaPrima> ListarDetalleSolicitud(int idSolicitudMP)
        {
            if (idSolicitudMP <= 0)
                return new List<entDetalleSolicitudMateriaPrima>();
            return datSalidaAbastecimiento.Instancia.ListarDetalleSolicitud(idSolicitudMP);
        }

        public List<entSalidaAbastecimiento> Listar()
        {
            return datSalidaAbastecimiento.Instancia.Listar();
        }

        public List<entDetalleSalidaAbastecimiento> ListarDetalle(int idSalida)
        {
            if (idSalida <= 0)
                return new List<entDetalleSalidaAbastecimiento>();
            return datSalidaAbastecimiento.Instancia.ListarDetalle(idSalida);
        }

        public bool VerificarDisponibilidadStock(int idSolicitudMP, out string detalleFaltante)
        {
            if (idSolicitudMP <= 0)
                throw new ArgumentException("Debe seleccionar una solicitud de materia prima válida.");

            List<entDetalleSolicitudMateriaPrima> detalles = ListarDetalleSolicitud(idSolicitudMP);
            HashSet<int> silosOperativos = new HashSet<int>(
                datSilo.Instancia.Listar(false)
                    .Where(s => string.Equals(s.EstadoOperativo, "OPERATIVO", StringComparison.OrdinalIgnoreCase))
                    .Select(s => s.IdSilo));

            Dictionary<int, decimal> stockOperativoPorInsumo = datConsultas.Instancia.ConsultarExistenciasSilo(null, null)
                .Where(l => silosOperativos.Contains(l.IdSilo))
                .GroupBy(l => l.IdMateriaPrima)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.SaldoDisponibleToneladas));

            List<entMateriaPrima> materiasPrimas = datMateriaPrima.Instancia.Listar(true);
            foreach (entMateriaPrima mp in materiasPrimas)
            {
                mp.StockActual = stockOperativoPorInsumo.ContainsKey(mp.IdMateriaPrima)
                    ? stockOperativoPorInsumo[mp.IdMateriaPrima]
                    : 0m;
            }

            return EvaluarDisponibilidadStock(detalles, materiasPrimas, out detalleFaltante);
        }

        public bool EvaluarDisponibilidadStock(
            List<entDetalleSolicitudMateriaPrima> detalles,
            List<entMateriaPrima> materiasPrimas,
            out string detalleFaltante)
        {
            detalleFaltante = string.Empty;
            if (detalles == null || detalles.Count == 0)
            {
                detalleFaltante = "La solicitud seleccionada no contiene materias primas detalladas.";
                return false;
            }

            List<string> faltantes = new List<string>();
            Dictionary<int, decimal> stockPorInsumo = new Dictionary<int, decimal>();
            if (materiasPrimas != null)
            {
                foreach (entMateriaPrima mp in materiasPrimas)
                {
                    stockPorInsumo[mp.IdMateriaPrima] = mp.StockActual;
                }
            }

            foreach (entDetalleSolicitudMateriaPrima item in detalles)
            {
                decimal disponible = stockPorInsumo.ContainsKey(item.IdMateriaPrima)
                    ? stockPorInsumo[item.IdMateriaPrima]
                    : 0m;

                if (disponible < item.CantidadRequeridaToneladas)
                {
                    decimal deficit = item.CantidadRequeridaToneladas - disponible;
                    faltantes.Add(string.Format(
                        "- {0}: Requerido {1:N2} TM | Disponible {2:N2} TM | Faltante {3:N2} TM",
                        item.NombreMateriaPrima,
                        item.CantidadRequeridaToneladas,
                        disponible,
                        deficit));
                }
            }

            detalleFaltante = string.Join(Environment.NewLine, faltantes);
            return faltantes.Count == 0;
        }

        public bool Registrar(entSalidaAbastecimiento ent)
        {
            if (ent == null || ent.IdSolicitudMP <= 0)
                throw new ArgumentException("Debe seleccionar una solicitud de materia prima pendiente.");
            return datSalidaAbastecimiento.Instancia.Registrar(ent);
        }

        public bool Anular(int idSalida)
        {
            if (idSalida <= 0)
                throw new ArgumentException("Debe seleccionar una salida de abastecimiento válida.");
            return datSalidaAbastecimiento.Instancia.Anular(idSalida);
        }
    }
}
