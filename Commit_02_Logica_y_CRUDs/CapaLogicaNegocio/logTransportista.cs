using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logTransportista
    {
        #region singleton
        private static readonly logTransportista _instancia = new logTransportista();
        public static logTransportista Instancia
        {
            get { return logTransportista._instancia; }
        }
        #endregion

        public List<entTransportista> Listar(bool incluirInactivos = false)
        {
            return datTransportista.Instancia.Listar(incluirInactivos);
        }

        public List<entTransportista> Buscar(string texto, bool incluirInactivos = false)
        {
            return datTransportista.Instancia.Buscar(texto, incluirInactivos);
        }

        public bool Insertar(entTransportista ent)
        {
            Validar(ent, false);
            return datTransportista.Instancia.Insertar(ent);
        }

        public bool Actualizar(entTransportista ent)
        {
            Validar(ent, true);
            return datTransportista.Instancia.Actualizar(ent);
        }

        public bool Inhabilitar(int idTransportista)
        {
            if (idTransportista <= 0)
                throw new ArgumentException("Debe seleccionar un transportista válido.");
            return datTransportista.Instancia.Inhabilitar(idTransportista);
        }

        private static void Validar(entTransportista ent, bool esEdicion)
        {
            if (ent == null)
                throw new ArgumentException("Los datos del transportista son obligatorios.");
            if (esEdicion && ent.IdTransportista <= 0)
                throw new ArgumentException("Debe seleccionar un transportista válido para editar.");

            string ruc = (ent.Ruc ?? string.Empty).Trim();
            if (ruc.Length != 11 || !ruc.All(char.IsDigit))
                throw new ArgumentException("El RUC del transportista debe contener exactamente 11 dígitos numéricos.");

            if (string.IsNullOrWhiteSpace(ent.RazonSocial))
                throw new ArgumentException("La razón social del transportista es obligatoria.");

            if (string.IsNullOrWhiteSpace(ent.LicenciaConducir))
                throw new ArgumentException("La licencia de conducir es obligatoria.");

            List<entTransportista> existentes = datTransportista.Instancia.Listar(true);
            if (existentes.Any(x => string.Equals(x.Ruc, ruc, StringComparison.OrdinalIgnoreCase) && (!esEdicion || x.IdTransportista != ent.IdTransportista)))
                throw new ArgumentException("Ya existe un transportista registrado con el RUC " + ruc + ".");

            ent.Ruc = ruc;
            ent.RazonSocial = ent.RazonSocial.Trim();
            ent.LicenciaConducir = ent.LicenciaConducir.Trim().ToUpperInvariant();
        }
    }
}
