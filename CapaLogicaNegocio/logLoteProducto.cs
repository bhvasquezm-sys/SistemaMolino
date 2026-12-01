using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logLoteProducto
    {
        public const decimal TemperaturaMinima = 80.00m;
        public const decimal TemperaturaMaxima = 85.00m;

        #region singleton
        private static readonly logLoteProducto _instancia = new logLoteProducto();
        public static logLoteProducto Instancia
        {
            get { return logLoteProducto._instancia; }
        }
        #endregion

        public List<entLoteProducto> Listar()
        {
            return datLoteProducto.Instancia.Listar();
        }

        public List<entConsumoInsumoLote> ListarConsumo(int idLoteProducto)
        {
            if (idLoteProducto <= 0)
                return new List<entConsumoInsumoLote>();
            return datLoteProducto.Instancia.ListarConsumo(idLoteProducto);
        }

        public List<entOrdenFabricacion> ListarOrdenesParaElaboracion()
        {
            return datOrdenFabricacion.Instancia.Listar()
                .Where(o => (o.Estado == "CONFIRMADO" || o.Estado == "EN_PROCESO") && o.FechaConfirmacionProduccion.HasValue)
                .ToList();
        }

        public List<entSalidaAbastecimiento> ListarSalidasDisponiblesPorOrden(int idOrdenFabricacion)
        {
            if (idOrdenFabricacion <= 0)
                return new List<entSalidaAbastecimiento>();

            HashSet<int> idsSolicitudesOrden = new HashSet<int>(
                datSolicitudMateriaPrima.Instancia.Listar()
                    .Where(s => s.IdOrdenFabricacion == idOrdenFabricacion && s.Estado != "ANULADO")
                    .Select(s => s.IdSolicitudMP));

            HashSet<int> salidasYaConsumidas = new HashSet<int>(
                datLoteProducto.Instancia.Listar()
                    .Where(lp => lp.Estado != "ANULADO")
                    .Select(lp => lp.IdSalida));

            return datSalidaAbastecimiento.Instancia.Listar()
                .Where(sa => sa.Estado == "COMPLETADO" && idsSolicitudesOrden.Contains(sa.IdSolicitudMP) && !salidasYaConsumidas.Contains(sa.IdSalida))
                .ToList();
        }

        public bool EvaluarCoberturaInsumos(
            int idOrdenFabricacion,
            int idSalida,
            out int idFormula,
            out int sacosEsperados,
            out decimal toneladasRequeridas,
            out decimal toneladasAbastecidas,
            out List<entFormulaDetalle> insumosFormula)
        {
            idFormula = 0;
            sacosEsperados = 0;
            toneladasRequeridas = 0m;
            toneladasAbastecidas = 0m;
            insumosFormula = new List<entFormulaDetalle>();

            if (idOrdenFabricacion <= 0 || idSalida <= 0)
                return false;

            entOrdenFabricacion orden = datOrdenFabricacion.Instancia.Listar()
                .FirstOrDefault(o => o.IdOrdenFabricacion == idOrdenFabricacion);
            entSalidaAbastecimiento salida = datSalidaAbastecimiento.Instancia.Listar()
                .FirstOrDefault(s => s.IdSalida == idSalida && s.Estado == "COMPLETADO");
            if (orden == null || salida == null)
                return false;

            List<entSolicitudMateriaPrima> solicitudes = datSolicitudMateriaPrima.Instancia.Listar();
            entSolicitudMateriaPrima solicitud = solicitudes.FirstOrDefault(s => s.IdSolicitudMP == salida.IdSolicitudMP);
            if (solicitud == null)
                return false;

            int idFormulaLocal = solicitud.IdFormula;
            idFormula = idFormulaLocal;
            entFormulaNutricional formula = datFormulaNutricional.Instancia.Listar(true)
                .FirstOrDefault(f => f.IdFormula == idFormulaLocal);
            if (formula == null)
                return false;

            entDetallePedidoVenta detPedido = datPedidoVenta.Instancia.ListarDetalle(orden.IdPedidoVenta)
                .FirstOrDefault(d => d.IdProducto == formula.IdProducto);
            if (detPedido == null)
                return false;

            toneladasRequeridas = detPedido.CantidadToneladas;
            sacosEsperados = detPedido.CantidadSacos;
            insumosFormula = datFormulaNutricional.Instancia.ListarDetalle(idFormulaLocal)
                .Where(d => d.Estado)
                .ToList();

            HashSet<int> idsSolicitudesMismaFormula = new HashSet<int>(
                solicitudes
                    .Where(s => s.IdOrdenFabricacion == idOrdenFabricacion && s.IdFormula == idFormulaLocal && s.Estado != "ANULADO")
                    .Select(s => s.IdSolicitudMP));

            HashSet<int> detalleSalidasConsumidas = new HashSet<int>();
            foreach (entLoteProducto lp in datLoteProducto.Instancia.Listar().Where(l => l.IdOrdenFabricacion == idOrdenFabricacion && l.Estado != "ANULADO"))
            {
                foreach (entConsumoInsumoLote cil in datLoteProducto.Instancia.ListarConsumo(lp.IdLoteProducto))
                {
                    detalleSalidasConsumidas.Add(cil.IdDetalleSalida);
                }
            }

            foreach (entSalidaAbastecimiento sa in datSalidaAbastecimiento.Instancia.Listar()
                .Where(s => s.Estado == "COMPLETADO" && idsSolicitudesMismaFormula.Contains(s.IdSolicitudMP)))
            {
                foreach (entDetalleSalidaAbastecimiento dsa in datSalidaAbastecimiento.Instancia.ListarDetalle(sa.IdSalida))
                {
                    if (!detalleSalidasConsumidas.Contains(dsa.IdDetalleSalida))
                    {
                        toneladasAbastecidas += dsa.CantidadExtraidaToneladas;
                    }
                }
            }

            return toneladasAbastecidas >= toneladasRequeridas;
        }

        public void ValidarCierreLote(entLoteProducto ent)
        {
            if (ent == null)
                throw new ArgumentException("Datos del lote de producto no válidos.");
            if (ent.IdOrdenFabricacion <= 0)
                throw new ArgumentException("Debe seleccionar una orden de fabricación habilitada.");
            if (ent.IdSalida <= 0)
                throw new ArgumentException("Debe seleccionar una salida de abastecimiento completada.");
            if (ent.IdOperario <= 0)
                throw new ArgumentException("Debe seleccionar un operario de producción responsable.");
            if (!ent.InsumosCompletos)
                throw new ArgumentException("Cierre bloqueado: debe confirmar que los insumos están completos al 100 %. Si faltan insumos, genere una solicitud complementaria.");
            if (ent.TemperaturaPeletizado < TemperaturaMinima || ent.TemperaturaPeletizado > TemperaturaMaxima)
            {
                throw new ArgumentException(string.Format(
                    "Control térmico rechazado: la temperatura de peletizado ({0:N2} °C) debe estar entre {1:N2} °C y {2:N2} °C.",
                    ent.TemperaturaPeletizado,
                    TemperaturaMinima,
                    TemperaturaMaxima));
            }
            if (ent.CantidadSacos <= 0)
                throw new ArgumentException("La cantidad de sacos elaborados debe ser mayor a cero.");

            int idFormula;
            int sacosEsperados;
            decimal toneladasReq;
            decimal toneladasAbast;
            List<entFormulaDetalle> insumosFormula;
            bool cubre100 = EvaluarCoberturaInsumos(
                ent.IdOrdenFabricacion,
                ent.IdSalida,
                out idFormula,
                out sacosEsperados,
                out toneladasReq,
                out toneladasAbast,
                out insumosFormula);

            if (!cubre100)
                throw new ArgumentException("Los insumos abastecidos disponibles no cubren el 100 % de la fórmula requerida. Emita y atienda una Solicitud de Materia Prima complementaria.");

            if (sacosEsperados > 0 && ent.CantidadSacos != sacosEsperados)
                throw new ArgumentException(string.Format("La cantidad de sacos elaborados ({0}) debe coincidir exactamente con los sacos requeridos del producto en la orden ({1} sacos).", ent.CantidadSacos, sacosEsperados));
        }

        public bool Registrar(entLoteProducto ent)
        {
            ValidarCierreLote(ent);
            return datLoteProducto.Instancia.Registrar(ent);
        }

        public bool Anular(int idLoteProducto)
        {
            if (idLoteProducto <= 0)
                throw new ArgumentException("Debe seleccionar un lote de producto válido.");
            return datLoteProducto.Instancia.Anular(idLoteProducto);
        }
    }
}
