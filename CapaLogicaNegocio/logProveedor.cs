using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logProveedor
    {
        #region singleton
        private static readonly logProveedor _instancia = new logProveedor();
        public static logProveedor Instancia
        {
            get { return logProveedor._instancia; }
        }
        #endregion

        public List<entProveedor> Listar(bool incluirInactivos = false)
        {
            return datProveedor.Instancia.Listar(incluirInactivos);
        }

        public List<entProveedor> Buscar(string texto, bool incluirInactivos = false)
        {
            return datProveedor.Instancia.Buscar(texto, incluirInactivos);
        }

        public bool Insertar(entProveedor ent)
        {
            Validar(ent, false);
            return datProveedor.Instancia.Insertar(ent);
        }

        public bool Actualizar(entProveedor ent)
        {
            Validar(ent, true);
            return datProveedor.Instancia.Actualizar(ent);
        }

        public bool Inhabilitar(int idProveedor)
        {
            if (idProveedor <= 0)
                throw new ArgumentException("Debe seleccionar un proveedor válido.");
            return datProveedor.Instancia.Inhabilitar(idProveedor);
        }

        private static void Validar(entProveedor ent, bool esEdicion)
        {
            if (ent == null)
                throw new ArgumentException("Los datos del proveedor son obligatorios.");
            if (esEdicion && ent.IdProveedor <= 0)
                throw new ArgumentException("Debe seleccionar un proveedor válido para editar.");

            string ruc = (ent.Ruc ?? string.Empty).Trim();
            if (ruc.Length != 11 || !ruc.All(char.IsDigit))
                throw new ArgumentException("El RUC del proveedor debe contener exactamente 11 dígitos numéricos.");

            if (string.IsNullOrWhiteSpace(ent.RazonSocial))
                throw new ArgumentException("La razón social del proveedor es obligatoria.");

            if (string.IsNullOrWhiteSpace(ent.Direccion))
                throw new ArgumentException("La dirección del proveedor es obligatoria.");

            List<entProveedor> existentes = datProveedor.Instancia.Listar(true);
            bool rucDuplicado = existentes.Any(x =>
                string.Equals(x.Ruc, ruc, StringComparison.OrdinalIgnoreCase) &&
                (!esEdicion || x.IdProveedor != ent.IdProveedor));

            if (rucDuplicado)
                throw new ArgumentException("Ya existe un proveedor registrado con el RUC " + ruc + ".");

            ent.Ruc = ruc;
            ent.RazonSocial = ent.RazonSocial.Trim();
            ent.Direccion = ent.Direccion.Trim();
        }
    }
}
