using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logFormaPago
    {
        #region singleton
        private static readonly logFormaPago _instancia = new logFormaPago();
        public static logFormaPago Instancia
        {
            get { return logFormaPago._instancia; }
        }
        #endregion

        public List<entFormaPago> Listar(bool incluirInactivos = false)
        {
            return datFormaPago.Instancia.Listar(incluirInactivos);
        }

        public List<entFormaPago> Buscar(string texto, bool incluirInactivos = false)
        {
            return datFormaPago.Instancia.Buscar(texto, incluirInactivos);
        }

        public bool Insertar(entFormaPago ent)
        {
            Validar(ent, false);
            return datFormaPago.Instancia.Insertar(ent);
        }

        public bool Actualizar(entFormaPago ent)
        {
            Validar(ent, true);
            return datFormaPago.Instancia.Actualizar(ent);
        }

        public bool Inhabilitar(int idFormaPago)
        {
            if (idFormaPago <= 0)
                throw new ArgumentException("Debe seleccionar una forma de pago válida.");
            return datFormaPago.Instancia.Inhabilitar(idFormaPago);
        }

        private static void Validar(entFormaPago ent, bool esEdicion)
        {
            if (ent == null)
                throw new ArgumentException("Los datos de la forma de pago son obligatorios.");
            if (esEdicion && ent.IdFormaPago <= 0)
                throw new ArgumentException("Debe seleccionar una forma de pago válida para editar.");

            if (string.IsNullOrWhiteSpace(ent.Codigo))
                throw new ArgumentException("El código de la forma de pago es obligatorio.");

            if (string.IsNullOrWhiteSpace(ent.Descripcion))
                throw new ArgumentException("La descripción de la forma de pago es obligatoria.");

            if (ent.DiasCredito < 0)
                throw new ArgumentException("Los días de crédito deben ser mayores o iguales a cero.");

            string codigo = ent.Codigo.Trim().ToUpperInvariant();
            List<entFormaPago> existentes = datFormaPago.Instancia.Listar(true);
            bool codigoDuplicado = existentes.Any(x =>
                string.Equals(x.Codigo, codigo, StringComparison.OrdinalIgnoreCase) &&
                (!esEdicion || x.IdFormaPago != ent.IdFormaPago));

            if (codigoDuplicado)
                throw new ArgumentException("Ya existe una forma de pago con el código " + codigo + ".");

            ent.Codigo = codigo;
            ent.Descripcion = ent.Descripcion.Trim();
        }
    }
}
