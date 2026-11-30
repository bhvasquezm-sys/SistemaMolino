using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logUbicacionAlmacen
    {
        #region singleton
        private static readonly logUbicacionAlmacen _instancia = new logUbicacionAlmacen();
        public static logUbicacionAlmacen Instancia
        {
            get { return logUbicacionAlmacen._instancia; }
        }
        #endregion

        public List<entUbicacionAlmacen> Listar(bool incluirInactivos = false)
        {
            return datUbicacionAlmacen.Instancia.Listar(incluirInactivos);
        }

        public List<entUbicacionAlmacen> Buscar(string texto, bool incluirInactivos = false)
        {
            return datUbicacionAlmacen.Instancia.Buscar(texto, incluirInactivos);
        }

        public bool Insertar(entUbicacionAlmacen ent)
        {
            Validar(ent, false);
            return datUbicacionAlmacen.Instancia.Insertar(ent);
        }

        public bool Actualizar(entUbicacionAlmacen ent)
        {
            Validar(ent, true);
            return datUbicacionAlmacen.Instancia.Actualizar(ent);
        }

        public bool Inhabilitar(int idUbicacion)
        {
            if (idUbicacion <= 0)
                throw new ArgumentException("Debe seleccionar una ubicación de almacén válida.");
            return datUbicacionAlmacen.Instancia.Inhabilitar(idUbicacion);
        }

        private static void Validar(entUbicacionAlmacen ent, bool esEdicion)
        {
            if (ent == null)
                throw new ArgumentException("Los datos de la ubicación de almacén son obligatorios.");
            if (esEdicion && ent.IdUbicacion <= 0)
                throw new ArgumentException("Debe seleccionar una ubicación válida para editar.");

            if (string.IsNullOrWhiteSpace(ent.Codigo))
                throw new ArgumentException("El código de la ubicación es obligatorio.");

            if (string.IsNullOrWhiteSpace(ent.Zona))
                throw new ArgumentException("La zona de almacén es obligatoria.");

            if (string.IsNullOrWhiteSpace(ent.Pasillo))
                throw new ArgumentException("El pasillo es obligatorio.");

            if (ent.CapacidadSacos <= 0)
                throw new ArgumentException("La capacidad en sacos debe ser un número entero mayor a cero.");

            string codigo = ent.Codigo.Trim().ToUpperInvariant();
            string zona = ent.Zona.Trim().ToUpperInvariant();
            string pasillo = ent.Pasillo.Trim().ToUpperInvariant();

            List<entUbicacionAlmacen> existentes = datUbicacionAlmacen.Instancia.Listar(true);
            if (existentes.Any(x => string.Equals(x.Codigo, codigo, StringComparison.OrdinalIgnoreCase) && (!esEdicion || x.IdUbicacion != ent.IdUbicacion)))
                throw new ArgumentException("Ya existe una ubicación registrada con el código " + codigo + ".");

            if (existentes.Any(x =>
                string.Equals(x.Zona, zona, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(x.Pasillo, pasillo, StringComparison.OrdinalIgnoreCase) &&
                (!esEdicion || x.IdUbicacion != ent.IdUbicacion)))
                throw new ArgumentException("Ya existe una ubicación registrada para la combinación Zona/Pasillo (" + zona + " / " + pasillo + ").");

            if (esEdicion)
            {
                entUbicacionAlmacen actual = existentes.FirstOrDefault(x => x.IdUbicacion == ent.IdUbicacion);
                if (actual != null)
                {
                    if (ent.CapacidadSacos < actual.SacosOcupados)
                        throw new ArgumentException("La capacidad en sacos no puede ser menor a los sacos actualmente ocupados (" + actual.SacosOcupados + " sacos).");
                    if (!ent.Estado && actual.SacosOcupados > 0)
                        throw new ArgumentException("No se puede inhabilitar una ubicación con sacos actualmente internados.");
                }
            }

            ent.Codigo = codigo;
            ent.Zona = zona;
            ent.Pasillo = pasillo;
        }
    }
}
