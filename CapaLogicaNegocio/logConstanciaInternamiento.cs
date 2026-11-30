using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logConstanciaInternamiento
    {
        #region singleton
        private static readonly logConstanciaInternamiento _instancia = new logConstanciaInternamiento();
        public static logConstanciaInternamiento Instancia
        {
            get { return logConstanciaInternamiento._instancia; }
        }
        #endregion

        public List<entNotaTransferencia> ListarNotasConformesDisponibles()
        {
            return datConstanciaInternamiento.Instancia.ListarNotasTransferencia()
                .Where(n => n.EstadoRecepcionAlmacen == "CONFORME" && n.Estado == "CONFIRMADO")
                .ToList();
        }

        public List<entDetalleNotaTransferencia> ListarDetalleNotaTransferencia(int idNotaTransferencia)
        {
            if (idNotaTransferencia <= 0)
                return new List<entDetalleNotaTransferencia>();
            return datConstanciaInternamiento.Instancia.ListarDetalleNotaTransferencia(idNotaTransferencia);
        }

        public List<entConstanciaInternamiento> Listar()
        {
            return datConstanciaInternamiento.Instancia.Listar();
        }

        public void ValidarDatos(entConstanciaInternamiento ent, entNotaTransferencia nota, entUbicacionAlmacen ubicacion)
        {
            if (ent == null)
                throw new ArgumentException("Datos de constancia de internamiento no válidos.");
            if (ent.IdNotaTransferencia <= 0)
                throw new ArgumentException("Debe seleccionar una nota de transferencia interna conforme.");
            if (ent.IdUbicacion <= 0)
                throw new ArgumentException("Debe seleccionar una ubicación de almacén activa.");
            if (ent.CantidadSacos <= 0)
                throw new ArgumentException("La cantidad de sacos a internar debe ser mayor a cero.");

            if (nota != null)
            {
                if (nota.EstadoRecepcionAlmacen != "CONFORME" || nota.Estado != "CONFIRMADO")
                    throw new ArgumentException("La nota de transferencia seleccionada debe estar en estado CONFIRMADO con recepción CONFORME.");
                if (ent.CantidadSacos != nota.CantidadTotalSacos)
                {
                    throw new ArgumentException(string.Format(
                        "La cantidad de sacos ingresada ({0}) no coincide con el total de la nota de transferencia ({1} sacos).",
                        ent.CantidadSacos,
                        nota.CantidadTotalSacos));
                }
            }

            if (ubicacion != null)
            {
                if (!ubicacion.Estado)
                    throw new ArgumentException("La ubicación de almacén seleccionada está inhabilitada.");
                if (ent.CantidadSacos > ubicacion.SacosDisponibles)
                {
                    throw new ArgumentException(string.Format(
                        "La ubicación {0} solo dispone de espacio para {1} sacos.",
                        ubicacion.Codigo,
                        ubicacion.SacosDisponibles));
                }
            }
        }

        public bool Registrar(entConstanciaInternamiento ent, entNotaTransferencia notaSeleccionada = null, entUbicacionAlmacen ubicacionSeleccionada = null)
        {
            ValidarDatos(ent, notaSeleccionada, ubicacionSeleccionada);
            return datConstanciaInternamiento.Instancia.Registrar(ent);
        }

        public bool Anular(int idConstancia)
        {
            if (idConstancia <= 0)
                throw new ArgumentException("Debe seleccionar una constancia de internamiento válida.");
            return datConstanciaInternamiento.Instancia.Anular(idConstancia);
        }
    }
}
