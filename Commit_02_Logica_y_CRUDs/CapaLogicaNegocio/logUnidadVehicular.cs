using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logUnidadVehicular
    {
        #region singleton
        private static readonly logUnidadVehicular _instancia = new logUnidadVehicular();
        public static logUnidadVehicular Instancia
        {
            get { return logUnidadVehicular._instancia; }
        }
        #endregion

        public List<entUnidadVehicular> Listar(bool incluirInactivos = false)
        {
            return datUnidadVehicular.Instancia.Listar(incluirInactivos);
        }

        public List<entUnidadVehicular> Buscar(string texto, int? idTransportista = null, bool incluirInactivos = false)
        {
            return datUnidadVehicular.Instancia.Buscar(texto, idTransportista, incluirInactivos);
        }

        public bool Insertar(entUnidadVehicular ent)
        {
            Validar(ent, false);
            return datUnidadVehicular.Instancia.Insertar(ent);
        }

        public bool Actualizar(entUnidadVehicular ent)
        {
            Validar(ent, true);
            return datUnidadVehicular.Instancia.Actualizar(ent);
        }

        public bool Inhabilitar(int idUnidadVehicular)
        {
            if (idUnidadVehicular <= 0)
                throw new ArgumentException("Debe seleccionar una unidad vehicular válida.");
            return datUnidadVehicular.Instancia.Inhabilitar(idUnidadVehicular);
        }

        private static void Validar(entUnidadVehicular ent, bool esEdicion)
        {
            if (ent == null)
                throw new ArgumentException("Los datos de la unidad vehicular son obligatorios.");
            if (esEdicion && ent.IdUnidadVehicular <= 0)
                throw new ArgumentException("Debe seleccionar una unidad vehicular válida para editar.");

            if (ent.IdTransportista <= 0)
                throw new ArgumentException("Debe seleccionar un transportista activo.");

            if (string.IsNullOrWhiteSpace(ent.Placa))
                throw new ArgumentException("La placa de la unidad vehicular es obligatoria.");

            if (string.IsNullOrWhiteSpace(ent.Marca))
                throw new ArgumentException("La marca de la unidad vehicular es obligatoria.");

            if (ent.CapacidadToneladas <= 0m)
                throw new ArgumentException("La capacidad de carga en toneladas debe ser mayor a cero.");

            string placa = ent.Placa.Trim().ToUpperInvariant();
            List<entUnidadVehicular> existentes = datUnidadVehicular.Instancia.Listar(true);
            if (existentes.Any(x => string.Equals(x.Placa, placa, StringComparison.OrdinalIgnoreCase) && (!esEdicion || x.IdUnidadVehicular != ent.IdUnidadVehicular)))
                throw new ArgumentException("Ya existe una unidad vehicular registrada con la placa " + placa + ".");

            ent.Placa = placa;
            ent.Marca = ent.Marca.Trim();
        }
    }
}
