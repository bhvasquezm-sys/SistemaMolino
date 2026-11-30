using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logNotaIngreso
    {
        public const decimal HumedadMaximaPermitida = 14.00m;

        #region singleton
        private static readonly logNotaIngreso _instancia = new logNotaIngreso();
        public static logNotaIngreso Instancia
        {
            get { return logNotaIngreso._instancia; }
        }
        #endregion

        public List<entNotaIngreso> Listar()
        {
            return datNotaIngreso.Instancia.Listar();
        }

        public List<entLoteMateriaPrima> ListarDetalle(int idNotaIngreso)
        {
            if (idNotaIngreso <= 0)
                return new List<entLoteMateriaPrima>();
            return datNotaIngreso.Instancia.ListarDetalle(idNotaIngreso);
        }

        public List<entOrdenCompra> ListarOrdenesCompraPendientes()
        {
            return datOrdenCompra.Instancia.Listar()
                .Where(o => o.Estado == "PENDIENTE" || o.Estado == "ENVIADA" || o.Estado == "ATENDIDA_PARCIAL")
                .ToList();
        }

        public List<entDetalleOrdenCompra> ListarDetalleOrdenCompra(int idOrdenCompra)
        {
            if (idOrdenCompra <= 0)
                return new List<entDetalleOrdenCompra>();
            return datOrdenCompra.Instancia.ListarDetalle(idOrdenCompra);
        }

        public string EvaluarMotivosRechazo(entNotaIngreso ent)
        {
            if (ent == null)
                return string.Empty;

            List<string> motivos = new List<string>();
            if (ent.DiscrepanciaGuia)
            {
                motivos.Add("Discrepancia física detectada frente a la guía del proveedor.");
            }

            if (ent.Detalles != null)
            {
                if (ent.IdOrdenCompra > 0 && ent.Detalles.Count > 0)
                {
                    List<entDetalleOrdenCompra> detallesOc = datOrdenCompra.Instancia.ListarDetalle(ent.IdOrdenCompra);
                    bool excedeOSinCoincidencia = false;

                    foreach (IGrouping<int, entLoteMateriaPrima> grp in ent.Detalles.GroupBy(d => d.IdMateriaPrima))
                    {
                        entDetalleOrdenCompra lineaOc = detallesOc.FirstOrDefault(x => x.IdMateriaPrima == grp.Key);
                        decimal totalGuiaInsumo = grp.Sum(x => x.CantidadToneladas);
                        if (lineaOc == null || totalGuiaInsumo > lineaOc.SaldoPendienteToneladas)
                        {
                            excedeOSinCoincidencia = true;
                            break;
                        }
                    }

                    if (excedeOSinCoincidencia)
                    {
                        motivos.Add("Los granos o volúmenes de la guía exceden o no coinciden con el saldo pendiente de la Orden de Compra.");
                    }
                }

                List<entLoteMateriaPrima> conExcesoHumedad = ent.Detalles
                    .Where(d => d.PorcentajeHumedad > HumedadMaximaPermitida)
                    .ToList();

                if (conExcesoHumedad.Count > 0)
                {
                    decimal maxHumedad = conExcesoHumedad.Max(d => d.PorcentajeHumedad);
                    motivos.Add(string.Format(
                        "Humedad registrada ({0:N2} %) supera el límite máximo permitido de {1:N2} %.",
                        maxHumedad,
                        HumedadMaximaPermitida));
                }
            }

            return string.Join(" ", motivos);
        }

        public bool Registrar(entNotaIngreso ent)
        {
            ValidarRegistro(ent);
            return datNotaIngreso.Instancia.Registrar(ent);
        }

        public bool Anular(int idNotaIngreso)
        {
            if (idNotaIngreso <= 0)
                throw new ArgumentException("Debe seleccionar una nota de ingreso válida.");
            return datNotaIngreso.Instancia.Anular(idNotaIngreso);
        }

        public void ValidarRegistro(entNotaIngreso ent)
        {
            if (ent == null)
                throw new ArgumentException("Datos de nota de ingreso no válidos.");
            if (ent.IdOrdenCompra <= 0)
                throw new ArgumentException("Debe seleccionar una orden de compra pendiente.");
            if (string.IsNullOrWhiteSpace(ent.GuiaProveedor))
                throw new ArgumentException("Debe ingresar el número de guía del proveedor.");
            if (ent.Detalles == null || ent.Detalles.Count == 0)
                throw new ArgumentException("Debe detallar al menos un cargamento de materia prima.");

            foreach (entLoteMateriaPrima item in ent.Detalles)
            {
                if (item.IdMateriaPrima <= 0)
                    throw new ArgumentException("Debe seleccionar la materia prima en cada fila del detalle.");
                if (item.IdSilo <= 0)
                    throw new ArgumentException("Debe seleccionar un silo operativo destino en cada fila del detalle.");
                if (item.CantidadToneladas <= 0)
                    throw new ArgumentException("La cantidad en toneladas de cada lote debe ser mayor a cero.");
                if (item.PorcentajeHumedad < 0 || item.PorcentajeHumedad > 100)
                    throw new ArgumentException("El porcentaje de humedad debe estar entre 0.00 % y 100.00 %.");
            }

            string motivoAutomatico = EvaluarMotivosRechazo(ent);
            if (!string.IsNullOrEmpty(motivoAutomatico) && string.IsNullOrWhiteSpace(ent.ObservacionRechazo))
            {
                throw new ArgumentException("Cuando existe exceso de humedad (> 14 %) o discrepancia de guía, debe indicar la observación de rechazo.");
            }
        }
    }
}
