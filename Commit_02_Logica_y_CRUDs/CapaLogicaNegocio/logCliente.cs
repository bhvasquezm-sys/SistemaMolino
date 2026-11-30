using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logCliente
    {
        #region singleton
        private static readonly logCliente _instancia = new logCliente();
        public static logCliente Instancia
        {
            get { return logCliente._instancia; }
        }
        #endregion

        public List<entCliente> Listar(bool incluirInactivos = false)
        {
            return datCliente.Instancia.Listar(incluirInactivos);
        }

        public List<entCliente> Buscar(string texto, bool incluirInactivos = false)
        {
            return datCliente.Instancia.Buscar(texto, incluirInactivos);
        }

        public bool Insertar(entCliente ent)
        {
            Validar(ent, false);
            return datCliente.Instancia.Insertar(ent);
        }

        public bool Actualizar(entCliente ent)
        {
            Validar(ent, true);
            return datCliente.Instancia.Actualizar(ent);
        }

        public bool Inhabilitar(int idCliente)
        {
            if (idCliente <= 0)
                throw new ArgumentException("Debe seleccionar un cliente válido.");
            return datCliente.Instancia.Inhabilitar(idCliente);
        }

        private static void Validar(entCliente ent, bool esEdicion)
        {
            if (ent == null)
                throw new ArgumentException("Los datos del cliente son obligatorios.");
            if (esEdicion && ent.IdCliente <= 0)
                throw new ArgumentException("Debe seleccionar un cliente válido para editar.");

            string tipoDoc = (ent.TipoDocumento ?? string.Empty).Trim().ToUpperInvariant();
            if (tipoDoc != "RUC" && tipoDoc != "DNI")
                throw new ArgumentException("El tipo de documento del cliente debe ser RUC o DNI.");

            string numDoc = (ent.NumeroDocumento ?? string.Empty).Trim();
            if (tipoDoc == "RUC" && (numDoc.Length != 11 || !numDoc.All(char.IsDigit)))
                throw new ArgumentException("El número de RUC debe contener exactamente 11 dígitos numéricos.");
            if (tipoDoc == "DNI" && (numDoc.Length != 8 || !numDoc.All(char.IsDigit)))
                throw new ArgumentException("El número de DNI debe contener exactamente 8 dígitos numéricos.");

            if (string.IsNullOrWhiteSpace(ent.RazonSocial))
                throw new ArgumentException("La razón social o nombre del cliente es obligatorio.");

            if (string.IsNullOrWhiteSpace(ent.DireccionEntrega))
                throw new ArgumentException("La dirección de entrega del cliente es obligatoria.");

            List<entCliente> existentes = datCliente.Instancia.Listar(true);
            if (existentes.Any(x => string.Equals(x.NumeroDocumento, numDoc, StringComparison.OrdinalIgnoreCase) && (!esEdicion || x.IdCliente != ent.IdCliente)))
                throw new ArgumentException("Ya existe un cliente registrado con el número de documento " + numDoc + ".");

            ent.TipoDocumento = tipoDoc;
            ent.NumeroDocumento = numDoc;
            ent.RazonSocial = ent.RazonSocial.Trim();
            ent.DireccionEntrega = ent.DireccionEntrega.Trim();
        }
    }
}
