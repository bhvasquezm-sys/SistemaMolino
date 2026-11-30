using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logGuiaRemision
    {
        #region singleton
        private static readonly logGuiaRemision _instancia = new logGuiaRemision();
        public static logGuiaRemision Instancia
        {
            get { return logGuiaRemision._instancia; }
        }
        #endregion

        public List<entOrdenEnvio> ListarOrdenesEnvioAutorizadas()
        {
            List<entOrdenEnvio> ordenes = datGuiaRemision.Instancia.ListarOrdenesEnvio();
            List<entGuiaRemision> guias = datGuiaRemision.Instancia.Listar();

            HashSet<int> ordenesConGuiaActiva = new HashSet<int>(
                guias.Where(g => g.Estado != "ANULADO").Select(g => g.IdOrdenEnvio));

            return ordenes
                .Where(o => o.Estado == "CONFIRMADO" && o.IdConstancia.HasValue && !ordenesConGuiaActiva.Contains(o.IdOrdenEnvio))
                .ToList();
        }

        public List<entGuiaRemision> Listar()
        {
            return datGuiaRemision.Instancia.Listar();
        }

        public bool Registrar(entGuiaRemision ent)
        {
            if (ent == null || ent.IdOrdenEnvio <= 0)
                throw new ArgumentException("Debe seleccionar una orden de envío autorizada en estado CONFIRMADO.");
            return datGuiaRemision.Instancia.Registrar(ent);
        }

        public void ValidarCoincidenciaSalida(int idGuiaRemision, int cantidadSacosGuia, int cantidadFisicaValidada)
        {
            if (idGuiaRemision <= 0)
                throw new ArgumentException("Debe seleccionar una guía de remisión válida.");
            if (cantidadSacosGuia <= 0)
                throw new ArgumentException("La cantidad consignada en la guía no es válida.");
            if (cantidadFisicaValidada <= 0)
                throw new ArgumentException("Debe ingresar una cantidad física cargada mayor a cero.");
            if (cantidadFisicaValidada != cantidadSacosGuia)
            {
                throw new ArgumentException(string.Format(
                    "Discrepancia de conteo: la cantidad física cargada ({0} sacos) no coincide exactamente con la cantidad de la guía ({1} sacos). Salida no autorizada.",
                    cantidadFisicaValidada,
                    cantidadSacosGuia));
            }
        }

        public bool AutorizarSalida(int idGuiaRemision, int cantidadSacosGuia, int cantidadFisicaValidada)
        {
            ValidarCoincidenciaSalida(idGuiaRemision, cantidadSacosGuia, cantidadFisicaValidada);
            return datGuiaRemision.Instancia.AutorizarSalida(idGuiaRemision, cantidadFisicaValidada);
        }

        public bool RegistrarCargoEntrega(int idGuiaRemision, string codigoCargoEntrega)
        {
            if (idGuiaRemision <= 0)
                throw new ArgumentException("Debe seleccionar una guía de remisión válida.");
            if (string.IsNullOrWhiteSpace(codigoCargoEntrega))
                throw new ArgumentException("Debe ingresar el código de cargo de entrega para cerrar el despacho.");
            return datGuiaRemision.Instancia.RegistrarCargoEntrega(idGuiaRemision, codigoCargoEntrega);
        }

        public bool Anular(int idGuiaRemision)
        {
            if (idGuiaRemision <= 0)
                throw new ArgumentException("Debe seleccionar una guía de remisión válida.");
            return datGuiaRemision.Instancia.Anular(idGuiaRemision);
        }
    }
}
