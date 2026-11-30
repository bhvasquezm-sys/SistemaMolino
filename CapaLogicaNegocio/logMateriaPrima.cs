using System;
using System.Collections.Generic;
using System.Linq;
using CapaAccesoDatos;
using CapaEntidad;

namespace CapaLogicaNegocio
{
    public class logMateriaPrima
    {
        #region singleton
        private static readonly logMateriaPrima _instancia = new logMateriaPrima();
        public static logMateriaPrima Instancia
        {
            get { return logMateriaPrima._instancia; }
        }
        #endregion

        public List<entMateriaPrima> Listar(bool incluirInactivos = false)
        {
            return datMateriaPrima.Instancia.Listar(incluirInactivos);
        }

        public List<entMateriaPrima> Buscar(string texto, bool incluirInactivos = false)
        {
            return datMateriaPrima.Instancia.Buscar(texto, incluirInactivos);
        }

        public bool Insertar(entMateriaPrima ent)
        {
            Validar(ent, false);
            return datMateriaPrima.Instancia.Insertar(ent);
        }

        public bool Actualizar(entMateriaPrima ent)
        {
            Validar(ent, true);
            return datMateriaPrima.Instancia.Actualizar(ent);
        }

        public bool Inhabilitar(int idMateriaPrima)
        {
            if (idMateriaPrima <= 0)
                throw new ArgumentException("Debe seleccionar una materia prima válida.");
            return datMateriaPrima.Instancia.Inhabilitar(idMateriaPrima);
        }

        private static void Validar(entMateriaPrima ent, bool esEdicion)
        {
            if (ent == null)
                throw new ArgumentException("Los datos de la materia prima son obligatorios.");
            if (esEdicion && ent.IdMateriaPrima <= 0)
                throw new ArgumentException("Debe seleccionar una materia prima válida para editar.");

            if (string.IsNullOrWhiteSpace(ent.Codigo))
                throw new ArgumentException("El código de la materia prima es obligatorio.");

            if (string.IsNullOrWhiteSpace(ent.Nombre))
                throw new ArgumentException("El nombre de la materia prima es obligatorio.");

            if (string.IsNullOrWhiteSpace(ent.UnidadMedida))
                throw new ArgumentException("La unidad de medida es obligatoria.");

            if (ent.StockMinimo <= 0m)
                throw new ArgumentException("El stock mínimo debe ser un valor numérico positivo mayor a cero.");

            string codigo = ent.Codigo.Trim().ToUpperInvariant();
            string nombre = ent.Nombre.Trim();

            List<entMateriaPrima> existentes = datMateriaPrima.Instancia.Listar(true);
            if (existentes.Any(x => string.Equals(x.Codigo, codigo, StringComparison.OrdinalIgnoreCase) && (!esEdicion || x.IdMateriaPrima != ent.IdMateriaPrima)))
                throw new ArgumentException("Ya existe una materia prima registrada con el código " + codigo + ".");

            if (existentes.Any(x => string.Equals(x.Nombre, nombre, StringComparison.OrdinalIgnoreCase) && (!esEdicion || x.IdMateriaPrima != ent.IdMateriaPrima)))
                throw new ArgumentException("Ya existe una materia prima registrada con el nombre " + nombre + ".");

            if (esEdicion && !ent.Estado)
            {
                entMateriaPrima actual = existentes.FirstOrDefault(x => x.IdMateriaPrima == ent.IdMateriaPrima);
                if (actual != null && actual.StockActual > 0m)
                    throw new ArgumentException("No se puede inhabilitar una materia prima que aún posee stock disponible en silos.");
            }

            ent.Codigo = codigo;
            ent.Nombre = nombre;
            ent.UnidadMedida = ent.UnidadMedida.Trim().ToUpperInvariant();
        }
    }
}
